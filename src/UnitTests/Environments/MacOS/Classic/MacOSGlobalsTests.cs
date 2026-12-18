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
using Reko.Core;
using Reko.Core.Serialization;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Reko.UnitTests.Environments.MacOS.Classic
{
    /// <summary>
    /// Checks the MacOSGlobals.xml memory map of Mac OS Classic low-memory globals.
    /// </summary>
    [TestFixture]
    public class MacOSGlobalsTests
    {
        private static MemoryMap_v1 LoadMemoryMap()
        {
            var path = Path.Combine(
                FileUnitTester.TestDirectory, "..",
                "Environments", "MacOS", "Classic", "MacOSGlobals.xml");
            using var stm = File.OpenRead(path);
            var mmap = MemoryMap_v1.Deserialize(stm);
            Assert.IsNotNull(mmap);
            return mmap!;
        }

        private static Dictionary<string, GlobalVariable_v1> Globals(MemoryMap_v1 mmap)
        {
            return mmap.Segments!
                .SelectMany(s => s.Globals ?? new List<GlobalVariable_v1>())
                .ToDictionary(g => g.Name!);
        }

        [Test]
        public void MacGlobals_Deserialize_LowMemSegment()
        {
            var mmap = LoadMemoryMap();

            Assert.AreEqual(1, mmap.Segments!.Length);
            var seg = mmap.Segments[0];
            Assert.AreEqual("LowMem", seg.Name);
            Assert.AreEqual("00000000", seg.Address);
            Assert.AreEqual("1000", seg.Size);
            Assert.Greater(seg.Globals!.Count, 300);
        }

        [Test]
        public void MacGlobals_AllGlobalsHaveAddressesAndTypes()
        {
            var mmap = LoadMemoryMap();
            var addrs = new HashSet<ulong>();
            foreach (var g in mmap.Segments!.SelectMany(s => s.Globals!))
            {
                Assert.IsTrue(Address.TryParse32(g.Address, out var addr), $"Bad address for {g.Name}");
                Assert.Less(addr.ToLinear(), 0x1000ul, g.Name);
                Assert.IsTrue(addrs.Add(addr.ToLinear()), $"Duplicate address for {g.Name}");
                Assert.IsNotNull(g.DataType, $"Missing type for {g.Name}");
            }
        }

        [Test]
        public void MacGlobals_WellKnownGlobals()
        {
            var globals = Globals(LoadMemoryMap());

            void AssertGlobal(string name, string addr, string expectedType)
            {
                var g = globals[name];
                Assert.AreEqual(addr, g.Address, name);
                Assert.AreEqual(expectedType, g.DataType!.ToString(), name);
            }

            AssertGlobal("CurrentA5", "00000904", "Ptr");
            AssertGlobal("TheZone", "00000118", "THz");
            AssertGlobal("Ticks", "0000016A", "prim(UnsignedInt,4)");
            AssertGlobal("MemErr", "00000220", "prim(SignedInt,2)");
            AssertGlobal("CurApName", "00000910", "Str31");
            AssertGlobal("WindowList", "000009D6", "WindowPtr");
        }
    }
}
