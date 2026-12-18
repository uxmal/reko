#region License
/* 
 * Copyright (C) 1999-2026 John Källén.
 *
 * This program is free software; you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation; either version 2, or (at your option)
 * any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with this program; see the file COPYING.  If not, write to
 * the Free Software Foundation, 675 Mass Ave, Cambridge, MA 02139, USA.
 */
#endregion

using Reko.Core;
using Reko.Core.Loading;
using Reko.Core.Memory;
using Reko.Core.Services;
using Reko.Environments.MacOS.Classic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Reko.ImageLoaders.MzExe.Pe
{
    /// <summary>
    /// Loads m68k PE images produced by Microsoft Visual C++ Cross-Development
    /// Edition for Macintosh as classic MacOS 68k programs.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The PE file produced by the Visual C++ linker is not run as is; the 
    /// Microsoft tools (mfile.exe and mrc.exe) convert it to a Macintosh
    /// resource fork. Each PE section holds the contents of one Macintosh 
    /// resource. The format of the PE file is undocumented. The layout
    /// below was worked out from example binaries:
    /// </para>
    /// <list type="bullet">
    /// <item>The <c>.resmap</c> section has one 6-byte entry for each section
    /// in the section table, in section table order: the four-character 
    /// resource type stored as a little-endian 32-bit integer (so 'CODE' 
    /// appears as the bytes "EDOC"), followed by the resource ID as a 
    /// little-endian 16-bit integer. Entries whose type is 0 (such as the one
    /// for <c>.resmap</c> itself) don't correspond to a resource.</item>
    /// <item>CODE sections other than CODE 0 start with the usual 4-byte 
    /// CODE resource header (offset of the first jump table entry and number
    /// of jump table entries).</item>
    /// <item>CODE 0 (<c>.jtable</c>) is the usual jump table resource.</item>
    /// <item>The DATA sections <c>.data</c>, <c>.CRT</c> and <c>.bss</c> are
    /// laid out contiguously, and their total size is the size of the global
    /// area below A5. Their virtual addresses mirror the layout of the 
    /// A5 world: A5 points to the end of the last of them. The 
    /// <c>.dfix</c> DATA section holds fixups and is not part of the A5 world.
    /// </item>
    /// <item>The <c>;;afp0</c> section holds the Finder info of the file (type 
    /// and creator) in AFP_FileInfo format, and <c>.mscv</c> holds 
    /// further resource information for the Microsoft tools.</item>
    /// </list>
    /// </remarks>
    public class MacOSClassicPeLoader
    {
        /// <summary>
        /// Name of the PE section that maps sections to resources.
        /// </summary>
        public const string ResourceMapSectionName = ".resmap";

        /// <summary>
        /// Section characteristic IMAGE_SCN_LNK_OTHER, used by the Microsoft 
        /// tools to mark sections that are not loaded into memory.
        /// </summary>
        private const ulong IMAGE_SCN_LNK_OTHER = 0x00000100;

        private readonly IServiceProvider services;
        private readonly IProcessorArchitecture arch;
        private readonly byte[] rawImage;
        private readonly IReadOnlyList<PeImageLoader.PeSection> sections;
        private readonly IEventListener listener;

        /// <summary>
        /// Constructs a loader.
        /// </summary>
        /// <param name="services"><see cref="IServiceProvider"/> instance.</param>
        /// <param name="arch">The m68k architecture.</param>
        /// <param name="rawImage">The bytes of the PE file.</param>
        /// <param name="sections">The PE sections, in section table order.</param>
        public MacOSClassicPeLoader(
            IServiceProvider services,
            IProcessorArchitecture arch,
            byte[] rawImage,
            IEnumerable<PeImageLoader.PeSection> sections)
        {
            this.services = services;
            this.arch = arch;
            this.rawImage = rawImage;
            this.sections = sections
                .Where(s => s.Index >= 0)
                .OrderBy(s => s.Index)
                .ToArray();
            this.listener = services.RequireService<IEventListener>();
        }

        /// <summary>
        /// An entry in the resource map.
        /// </summary>
        /// <param name="ResourceType">Four-character resource type.</param>
        /// <param name="ResourceId">Resource ID.</param>
        public record ResourceMapEntry(string ResourceType, ushort ResourceId);

        /// <summary>
        /// Returns the <c>.resmap</c> section, if there is one.
        /// </summary>
        public static PeImageLoader.PeSection? FindResourceMapSection(IEnumerable<PeImageLoader.PeSection> sections)
        {
            return sections.FirstOrDefault(s => s.Index >= 0 && s.Name == ResourceMapSectionName);
        }

        /// <summary>
        /// Parses the contents of a <c>.resmap</c> section.
        /// </summary>
        /// <param name="bytes">Contents of the section.</param>
        /// <returns>One item for each section, in section table order. The item
        /// is null if the section doesn't correspond to a resource.
        /// </returns>
        public static List<ResourceMapEntry?> ParseResourceMap(byte[] bytes)
        {
            var result = new List<ResourceMapEntry?>();
            for (int offset = 0; offset + 6 <= bytes.Length; offset += 6)
            {
                var uType = ByteMemoryArea.ReadLeUInt32(bytes, offset);
                var id = ByteMemoryArea.ReadLeUInt16(bytes, offset + 4);
                if (uType == 0)
                {
                    result.Add(null);
                    continue;
                }
                // The type is stored as a little-endian integer; the
                // characters of the type are those of the big-endian 
                // representation.
                var abType = new[]
                {
                    (byte) (uType >> 24),
                    (byte) (uType >> 16),
                    (byte) (uType >> 8),
                    (byte) uType,
                };
                result.Add(new ResourceMapEntry(Encoding.Latin1.GetString(abType), id));
            }
            return result;
        }

        /// <summary>
        /// Loads the PE image as a classic MacOS program.
        /// </summary>
        /// <param name="addrLoad">Address at which to load the image.</param>
        /// <param name="sPlatformOverride">Optional platform to use instead of 
        /// classic MacOS.</param>
        /// <param name="programName">The name of the program.</param>
        /// <returns>The loaded program, or null if the platform isn't 
        /// classic MacOS.</returns>
        public Program? Load(Address addrLoad, string? sPlatformOverride, string programName)
        {
            var resmapSection = FindResourceMapSection(sections);
            if (resmapSection is null)
                return null;
            if (Platform.Load(services, "macOs", sPlatformOverride, arch) is not MacOSClassic platform)
                return null;

            var resmap = ParseResourceMap(SectionBytes(resmapSection));
            var segmentMap = new SegmentMap(addrLoad);
            var program = new Program(new ByteProgramMemory(segmentMap), arch, platform)
            {
                Name = programName
            };
            var builder = new ClassicProgramBuilder(platform, program);
            var a5DataSections = new List<PeImageLoader.PeSection>();
            for (int i = 0; i < sections.Count; ++i)
            {
                var section = sections[i];
                var bytes = SectionBytes(section);
                var addr = addrLoad + section.VirtualAddress;
                var rsrc = i < resmap.Count ? resmap[i] : null;
                if (rsrc is null)
                {
                    // Not a resource: information used by the Microsoft tools.
                    segmentMap.AddSegment(new ImageSegment(
                        section.Name,
                        new ByteMemoryArea(addr, bytes),
                        AccessMode.Read));
                    continue;
                }
                if (rsrc.ResourceType == "CODE" && rsrc.ResourceId != 0)
                {
                    // Skip the CODE resource header, as the Segment Loader does.
                    if (bytes.Length < 4)
                    {
                        listener.Warn("Section {0} is too small to be a CODE resource.", section.Name);
                        continue;
                    }
                    bytes = bytes.AsSpan(4).ToArray();
                    addr += 4;
                }
                var segmentName = $"{rsrc.ResourceType}:{section.Name}#{rsrc.ResourceId}";
                builder.AddResource(rsrc.ResourceType, rsrc.ResourceId, segmentName, addr, bytes);
                if (rsrc.ResourceType == "DATA" && (section.Flags & IMAGE_SCN_LNK_OTHER) == 0)
                {
                    a5DataSections.Add(section);
                }
            }

            builder.AddMemoryMapSegments();
            var a5World = builder.BuildA5World();
            if (a5World is not null && builder.JumpTable is not null)
            {
                CopyDataToA5World(a5World, builder.JumpTable.BelowA5Size, a5DataSections);
            }

            // A classic MacOS application starts by calling the first
            // entry in the jump table.
            if (builder.JumpTableTargets.Count > 0)
            {
                var addrStart = builder.JumpTableTargets[0];
                if (!program.ImageSymbols.TryGetValue(addrStart, out var symStart))
                {
                    symStart = ImageSymbol.Procedure(arch, addrStart);
                    program.ImageSymbols.Add(addrStart, symStart);
                }
                program.EntryPoints[addrStart] = symStart;
            }
            return program;
        }

        /// <summary>
        /// Copies the initialized global data from the DATA sections into
        /// the area below A5 of the A5 world.
        /// </summary>
        private void CopyDataToA5World(
            ImageSegment a5World,
            uint belowA5Size,
            List<PeImageLoader.PeSection> dataSections)
        {
            if (dataSections.Count == 0)
                return;
            var mem = (ByteMemoryArea) a5World.MemoryArea;
            // A5 points to the end of the last data section.
            var vaA5 = dataSections.Max(s => (long) s.VirtualAddress + s.VirtualSize);
            var vaGlobalsStart = vaA5 - belowA5Size;
            foreach (var section in dataSections)
            {
                long offset = section.VirtualAddress - vaGlobalsStart;
                var size = Math.Min(section.SizeRawData, section.VirtualSize);
                if (offset < 0 || offset + size > belowA5Size)
                {
                    listener.Warn(
                        "DATA section {0} doesn't fit in the {1:X}-byte global area below A5.",
                        section.Name, 
                        belowA5Size);
                    continue;
                }
                Array.Copy(rawImage, section.OffsetRawData, mem.Bytes, offset, size);
            }
        }

        private byte[] SectionBytes(PeImageLoader.PeSection section)
        {
            var bytes = new byte[Math.Max(section.VirtualSize, section.SizeRawData)];
            var size = Math.Min(section.SizeRawData, (uint) Math.Max(0, rawImage.Length - (long) section.OffsetRawData));
            if (section.SizeRawData > 0)
            {
                Array.Copy(rawImage, section.OffsetRawData, bytes, 0, size);
            }
            return bytes;
        }
    }
}
