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

using NUnit.Framework;
using Reko.Arch.Motorola;
using Reko.Core;
using Reko.Core.Loading;
using Reko.Core.Memory;
using Reko.Core.Serialization;
using Reko.Environments.MacOS.Classic;
using System.Collections.Generic;
using System.ComponentModel.Design;

namespace Reko.UnitTests.Environments.MacOS.Classic
{
    [TestFixture]
    public class ClassicProgramBuilderTests
    {
        private MacOSClassic platform;
        private Program program;
        private ClassicProgramBuilder builder;

        [SetUp]
        public void Setup()
        {
            var sc = new ServiceContainer();
            var arch = new M68kArchitecture(sc, "m68k", new Dictionary<string, object>());
            this.platform = new MacOSClassic(sc, arch);
            this.program = new Program(new ByteProgramMemory(new SegmentMap(Address.Ptr32(0x1000))), arch, platform);
            this.builder = new ClassicProgramBuilder(platform, program);
        }

        private static byte[] JumpTable(uint aboveA5, uint belowA5, params (ushort offset, ushort segment)[] entries)
        {
            var mem = new ByteMemoryArea(Address.Ptr32(0), new byte[16 + 8 * entries.Length]);
            var w = new BeImageWriter(mem, 0);
            w.WriteBeUInt32(aboveA5);
            w.WriteBeUInt32(belowA5);
            w.WriteBeUInt32((uint) (8 * entries.Length));
            w.WriteBeUInt32(0x20);
            foreach (var (offset, segment) in entries)
            {
                w.WriteBeUInt16(offset);
                w.WriteBeUInt16(0x3F3C);        // move.w #segment,-(a7)
                w.WriteBeUInt16(segment);
                w.WriteBeUInt16(0xA9F0);        // _LoadSeg
            }
            return mem.Bytes;
        }

        [Test]
        public void Cpb_CodeAndData()
        {
            var code = new byte[] { 0x4E, 0x71, 0x4E, 0x75 };   // nop; rts
            builder.AddResource("CODE", 0, "CODE#0", Address.Ptr32(0x1000), JumpTable(0x40, 0x100, (2, 1)));
            var codeSeg = builder.AddResource("CODE", 1, "CODE#1", Address.Ptr32(0x1100), code);
            var dataSeg = builder.AddResource("DATA", 0, "DATA#0", Address.Ptr32(0x1200), new byte[8]);

            var a5World = builder.BuildA5World();

            Assert.IsTrue((codeSeg.Access & AccessMode.Execute) != 0, "CODE should be executable");
            Assert.IsTrue((dataSeg.Access & AccessMode.Execute) == 0, "DATA should not be executable");
            Assert.IsNotNull(a5World);
            Assert.AreSame(a5World, platform.A5World);
            Assert.AreEqual(0x100u, platform.A5Offset);
            Assert.AreEqual(0x140u, a5World!.Size);
            Assert.AreEqual(1, builder.JumpTableTargets.Count);
            Assert.AreEqual(Address.Ptr32(0x1102), builder.JumpTableTargets[0]);

            // The jump table entry in the A5 world is a 'jmp' to the routine.
            var rdr = a5World.MemoryArea.CreateBeReader(0x100 + 0x20);
            Assert.AreEqual(2, rdr.ReadBeUInt16());
            Assert.AreEqual(0x4EF9, rdr.ReadBeUInt16());
            Assert.AreEqual(0x1102u, rdr.ReadBeUInt32());
        }

        private void Given_LowMemoryMap()
        {
            platform.MemoryMap = new MemoryMap_v1
            {
                Segments = new[]
                {
                    new MemorySegment_v1
                    {
                        Name = "LowMem",
                        Address = "00000000",
                        Size = "1000",
                        Attributes = "rw",
                    }
                }
            };
        }

        [Test]
        public void Cpb_AddMemoryMapSegments()
        {
            Given_LowMemoryMap();
            builder.AddResource("CODE", 1, "CODE#1", Address.Ptr32(0x1100), new byte[] { 0x4E, 0x75 });

            var added = builder.AddMemoryMapSegments();

            Assert.AreEqual(1, added.Count);
            Assert.IsTrue(program.SegmentMap.TryFindSegment(Address.Ptr32(0x0904), out var seg));
            Assert.AreEqual("LowMem", seg.Name);
            Assert.AreEqual(0x1000u, seg.Size);
            Assert.AreEqual(AccessMode.ReadWrite, seg.Access);
        }

        [Test]
        public void Cpb_AddMemoryMapSegments_SkipOverlapping()
        {
            Given_LowMemoryMap();
            builder.AddResource("CODE", 1, "CODE#1", Address.Ptr32(0x0F00), new byte[0x200]);

            var added = builder.AddMemoryMapSegments();

            Assert.AreEqual(0, added.Count);
            Assert.IsFalse(program.SegmentMap.TryFindSegment(Address.Ptr32(0x0904), out _));
        }

        [Test]
        public void Cpb_NoJumpTable()
        {
            builder.AddResource("CODE", 1, "CODE#1", Address.Ptr32(0x1100), new byte[] { 0x4E, 0x75 });

            Assert.IsNull(builder.BuildA5World());
            Assert.AreEqual(0, builder.JumpTableTargets.Count);
        }
    }
}
