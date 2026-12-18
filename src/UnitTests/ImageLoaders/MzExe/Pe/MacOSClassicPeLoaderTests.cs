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
using Reko.ImageLoaders.MzExe.Pe;

namespace Reko.UnitTests.ImageLoaders.MzExe.Pe
{
    [TestFixture]
    public class MacOSClassicPeLoaderTests
    {
        [Test]
        public void MacPe_ParseResourceMap()
        {
            // Excerpt of the .resmap section of a PE produced by Visual C++ 4.0 
            // Cross-Development Edition for Macintosh.
            var bytes = new byte[]
            {
                0x45, 0x44, 0x4F, 0x43, 0x02, 0x00,     // 'CODE' 2
                0x45, 0x44, 0x4F, 0x43, 0x0A, 0x01,     // 'CODE' 0x10A
                0x41, 0x54, 0x41, 0x44, 0x00, 0x00,     // 'DATA' 0
                0x56, 0x43, 0x53, 0x4D, 0x00, 0x00,     // 'MSCV' 0
                0x00, 0x00, 0x00, 0x00, 0x00, 0x00,     // Not a resource.
                0x00, 0x00,                             // Padding
            };

            var resmap = MacOSClassicPeLoader.ParseResourceMap(bytes);

            Assert.AreEqual(5, resmap.Count);
            Assert.AreEqual(new MacOSClassicPeLoader.ResourceMapEntry("CODE", 2), resmap[0]);
            Assert.AreEqual(new MacOSClassicPeLoader.ResourceMapEntry("CODE", 0x10A), resmap[1]);
            Assert.AreEqual(new MacOSClassicPeLoader.ResourceMapEntry("DATA", 0), resmap[2]);
            Assert.AreEqual(new MacOSClassicPeLoader.ResourceMapEntry("MSCV", 0), resmap[3]);
            Assert.IsNull(resmap[4]);
        }
    }
}
