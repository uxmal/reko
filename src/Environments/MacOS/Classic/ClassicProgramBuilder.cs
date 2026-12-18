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
using Reko.Core.Serialization;
using Reko.Core.Services;
using Reko.Libraries.MacsBug;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace Reko.Environments.MacOS.Classic
{
    /// <summary>
    /// Builds a <see cref="Program"/> from the resources of a classic
    /// MacOS 68k program, the way the MacOS Segment Loader would: CODE resources
    /// become executable segments, the jump table in CODE 0 is used to build
    /// the A5 world, and all other resources become non-executable segments.
    /// </summary>
    /// <remarks>
    /// References: Inside Macintosh: Processes (Segment Manager).
    /// </remarks>
    public class ClassicProgramBuilder
    {
        private readonly MacOSClassic platform;
        private readonly IProcessorArchitecture arch;
        private readonly Program program;
        private readonly Dictionary<int, ImageSegment> codeSegs;
        private readonly List<Address> jumpTableTargets;

        /// <summary>
        /// Creates a builder that adds resources to <paramref name="program"/>.
        /// </summary>
        public ClassicProgramBuilder(MacOSClassic platform, Program program)
        {
            this.platform = platform;
            this.arch = platform.Architecture;
            this.program = program;
            this.codeSegs = new Dictionary<int, ImageSegment>();
            this.jumpTableTargets = new List<Address>();
        }

        /// <summary>
        /// The jump table found in CODE 0, if any.
        /// </summary>
        public ResourceFork.JumpTable? JumpTable { get; private set; }

        /// <summary>
        /// The addresses of the routines referred to by the jump table, in
        /// jump table order. These are only available after 
        /// <see cref="BuildA5World"/> has been called. The first entry is the 
        /// entry point of an application.
        /// </summary>
        public IReadOnlyList<Address> JumpTableTargets => jumpTableTargets;

        /// <summary>
        /// Returns true if a resource of type <paramref name="resourceType"/> contains
        /// executable code.
        /// </summary>
        public static bool IsCodeResourceType(string resourceType)
        {
            switch (resourceType)
            {
            case "CODE":
            case "INIT":
            case "cdev":
            case "DRVR":
                return true;
            default:
                return false;
            }
        }

        /// <summary>
        /// Adds a resource to the program as an image segment.
        /// </summary>
        /// <param name="resourceType">The four-character type of the resource.</param>
        /// <param name="resourceId">The resource ID.</param>
        /// <param name="segmentName">The name of the resulting image segment.</param>
        /// <param name="addrSegment">The address at which the segment is placed.</param>
        /// <param name="abSegment">The contents of the segment. For CODE 
        /// resources other than CODE 0, this is the code following the 4-byte
        /// CODE resource header.</param>
        /// <returns>The image segment that was added to the program.</returns>
        public ImageSegment AddResource(
            string resourceType,
            ushort resourceId,
            string segmentName,
            Address addrSegment,
            byte[] abSegment)
        {
            var memSeg = new ByteMemoryArea(addrSegment, abSegment);
            var segment = program.SegmentMap.AddSegment(new ImageSegment(
                segmentName,
                memSeg,
                AccessMode.Read));
            switch (resourceType)
            {
            case "CODE":
                if (resourceId == 0)
                {
                    this.JumpTable = ProcessJumpTable(memSeg);
                }
                else
                {
                    AddCodeSegment(resourceId, memSeg, segment);
                }
                break;
            case "INIT":
                AddCodeSegment(resourceId, memSeg, segment);
                AddEntryPoint(ImageSymbol.Procedure(arch, segment.Address, $"Init_{segment.Address}"));
                break;
            case "cdev":
                AddCodeSegment(resourceId, memSeg, segment);
                AddEntryPoint(ImageSymbol.Procedure(arch, segment.Address, $"CDev_{segment.Address}"));
                break;
            case "DRVR":
                AddCodeSegment(resourceId, memSeg, segment);
                AddEntryPoint(ImageSymbol.Procedure(arch, segment.Address, $"Drvr_{segment.Address}"));
                AddDriverMethods(memSeg);
                break;
            }
            return segment;
        }

        /// <summary>
        /// Adds the segments of the platform's memory map to the program. For
        /// classic MacOS this is the low-memory area holding the system 
        /// global variables (see MacOSGlobals.xml). Having a segment there
        /// lets Reko name and type the low-memory globals accessed by the
        /// program.
        /// </summary>
        /// <remarks>
        /// A memory map segment that would overlap a segment already in the
        /// program is skipped, so that the program's own code and data are
        /// never displaced.
        /// </remarks>
        /// <returns>The segments that were added.</returns>
        public List<ImageSegment> AddMemoryMapSegments()
        {
            var added = new List<ImageSegment>();
            var sSegments = platform.MemoryMap?.Segments;
            if (sSegments is null)
                return added;
            var listener = platform.Services.GetService<IEventListener>() ?? NullEventListener.Instance;
            foreach (var sSegment in sSegments)
            {
                var segment = MemoryMap_v1.LoadSegment(sSegment, platform, listener);
                if (segment is null)
                    continue;
                if (OverlapsExistingSegment(segment))
                {
                    listener.Warn(
                        "Memory map segment {0} at {1} overlaps the program; it will not be used.",
                        segment.Name,
                        segment.Address);
                    continue;
                }
                program.SegmentMap.AddSegment(segment);
                added.Add(segment);
            }
            return added;
        }

        private bool OverlapsExistingSegment(ImageSegment segment)
        {
            var begin = segment.Address.ToLinear();
            var end = begin + segment.Size;
            return program.SegmentMap.Segments.Values.Any(s =>
            {
                var sBegin = s.Address.ToLinear();
                var sEnd = sBegin + s.Size;
                return begin < sEnd && sBegin < end;
            });
        }

        private void AddEntryPoint(ImageSymbol sym)
        {
            program.EntryPoints.Add(sym.Address, sym);
        }

        /// <summary>
        /// If a jump table was found in CODE 0, allocates an A5 world beyond 
        /// all the known segments, fills in its jump table, and adds it to 
        /// the program.
        /// </summary>
        /// <returns>The A5 world segment, or null if there was no jump table.</returns>
        public ImageSegment? BuildA5World()
        {
            if (JumpTable is null)
                return null;
            // Find an address beyond all known segments.
            var addr = program.SegmentMap.Segments.Values.Max(s => s.Address + s.Size)!.Align(0x10);
            var a5world = LoadA5World(JumpTable, addr);
            platform.A5World = a5world;
            platform.A5Offset = JumpTable.BelowA5Size;
            program.SegmentMap.AddSegment(a5world);
            return a5world;
        }

        /// <summary>
        /// Builds the MacOS A5World, based on the contents of the jump table in CODE#0.
        /// </summary>
        public ImageSegment LoadA5World(ResourceFork.JumpTable jt, Address addr)
        {
            var symbols = program.ImageSymbols;
            var size = jt.BelowA5Size + jt.AboveA5Size;
            var mem = new ByteMemoryArea(addr, new byte[size]);
            var w = new BeImageWriter(mem, jt.BelowA5Size + jt.JumpTableOffset);
            jumpTableTargets.Clear();
            foreach (var entry in jt.Entries)
            {
                w.WriteBeUInt16(entry.RoutineOffsetFromSegmentStart);
                int iSeg = (ushort) entry.Instruction;
                var targetSeg = codeSegs[iSeg];
                var addrDst = targetSeg.Address + entry.RoutineOffsetFromSegmentStart;
                if (!symbols.ContainsKey(addrDst))
                {
                    symbols.Add(addrDst, ImageSymbol.Procedure(arch, addrDst));
                }
                jumpTableTargets.Add(addrDst);
                w.WriteBeUInt16(0x4EF9);            // jmp (xxxxxxxxx).L
                w.WriteBeUInt32(addrDst.ToUInt32());
            }
            return new ImageSegment("A5World", mem, AccessMode.ReadWriteExecute);
        }

        private void AddCodeSegment(ushort resourceId, ByteMemoryArea memSeg, ImageSegment segment)
        {
            segment.Access |= AccessMode.Execute;
            codeSegs.Add(resourceId, segment);
            var macsBug = new SymbolScanner(arch, memSeg);
            var mbSymbols = macsBug.ScanForSymbols();
            foreach (var symbol in mbSymbols)
            {
                program.ImageSymbols[symbol.Address] = symbol;
            }
        }

        /// <summary>
        /// Create symbols for the driver routines.
        /// </summary>
        private void AddDriverMethods(ByteMemoryArea memSeg)
        {
            var symbols = program.ImageSymbols;
            void MakeSymbol(ByteMemoryArea mem, string prefix, string routineName, uint offset)
            {
                var name = $"{prefix}_{routineName}";
                var sym = ImageSymbol.Procedure(this.arch, mem.BaseAddress + offset + 4, name);
                symbols.Add(sym.Address, sym);
            }
            var rdr = memSeg.CreateBeReader(4 + 8);
            var offsetOpen = rdr.ReadBeUInt16();
            var offsetPrime = rdr.ReadBeUInt16();
            var offsetCtl = rdr.ReadBeUInt16();
            var offsetStatus = rdr.ReadBeUInt16();
            var offsetClose = rdr.ReadBeUInt16();
            var cbName = rdr.ReadByte();
            var abName = rdr.ReadBytes(cbName);
            var driverName = Encoding.UTF8.GetString(abName);
            var driverPrefix = NamingPolicy.SanitizeIdentifierName(driverName);
            MakeSymbol(memSeg, driverPrefix, "Open", offsetOpen);
            MakeSymbol(memSeg, driverPrefix, "Prime", offsetPrime);
            MakeSymbol(memSeg, driverPrefix, "Ctl", offsetCtl);
            MakeSymbol(memSeg, driverPrefix, "Status", offsetStatus);
            MakeSymbol(memSeg, driverPrefix, "Close", offsetClose);
        }

        /// <summary>
        /// Reads the jump table header and entries from a CODE 0 resource.
        /// </summary>
        public static ResourceFork.JumpTable ProcessJumpTable(ByteMemoryArea memJt)
        {
            var j = new ResourceFork.JumpTable();
            var ir = memJt.CreateBeReader(0);
            j.AboveA5Size = ir.ReadBeUInt32();
            j.BelowA5Size = ir.ReadBeUInt32();
            j.JumpTableSize = ir.ReadBeUInt32();
            j.JumpTableOffset = ir.ReadBeUInt32();
            uint size = j.JumpTableSize;
            while (size > 0)
            {
                var jte = new ResourceFork.JumpTableEntry();
                jte.RoutineOffsetFromSegmentStart = ir.ReadBeUInt16();
                jte.Instruction = ir.ReadBeUInt32();
                jte.LoadSegTrapNumber = ir.ReadBeUInt16();
                j.Entries.Add(jte);
                Debug.Print("{0}", jte);
                size -= 8;
            }
            return j;
        }
    }
}
