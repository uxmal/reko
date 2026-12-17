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
using Reko.Arch.X86;
using Reko.Core;
using Reko.Core.Loading;
using Reko.ImageLoaders.Elf;
using Reko.ImageLoaders.Elf.Relocators;
using System.Collections.Generic;
using System.ComponentModel.Design;

namespace Reko.UnitTests.ImageLoaders.Elf.Relocators
{
    [TestFixture]
    public class x86_64RelocatorTests : ElfRelocatorTestBase
    {
        protected override Address GetLoadAddress()
        {
            return Address.Ptr64(0x400000);
        }

        protected override IProcessorArchitecture GetArchitecture()
        {
            return new X86ArchitectureFlat64(new ServiceContainer(), "x86-protected-64", []);
        }

        protected override ElfRelocator CreateRelocator(ElfLoader loader, SortedList<Address, ImageSymbol> imageSymbols)
        {
            return new x86_64Relocator((ElfLoader64) loader, imageSymbols, []);
        }

        protected override ElfLoader CreateLoader()
        {
            var hdr = new ElfHeader
            {
                BinaryFileType = BinaryFileType.Executable,
            };
            var bin = new ElfBinaryImage(
                ImageLocation.FromUri("test.elf"),
                hdr,
                EndianServices.Little);
            return new ElfLoader64(
                new ServiceContainer(),
                bin,
                []);
        }

        [Test]
        public void ElfRel_x86_64_GlobDat_DefinedDataSymbol()
        {
            Given_section(".data", 0x600788, 0x100);
            Given_section(".got", 0x600900, 0x100);
            var sym = Given_symbol(7, "str", ElfSymbolType.STT_OBJECT, 1, 0x6007A0);
            var rel = Given_rel(0x600938, sym: 7, type: x86_64Rt.R_X86_64_GLOB_DAT);

            Given_Relocator();
            Given_Context();

            context.Update(rel, sym);
            var (addr, _) = relocator.RelocateEntry(context, rel, sym);

            Assert.AreEqual(0x600938ul, addr!.Value.ToLinear());
            Assert.IsTrue(context.TryReadUInt64(addr.Value, out ulong gotValue));
            Assert.AreEqual(0x6007A0ul, gotValue);
            Assert.IsTrue(program.ImportReferences.TryGetValue(addr.Value, out var impref));
            Assert.AreEqual("str", impref.EntryName);
            Assert.AreEqual(SymbolType.Data, impref.SymbolType);
        }

        [Test]
        public void ElfRel_x86_64_GlobDat_DefinedFunctionSymbol()
        {
            Given_section(".text", 0x4003C0, 0x300);
            Given_section(".got", 0x600900, 0x100);
            var sym = Given_symbol(3, "main", ElfSymbolType.STT_FUNC, 1, 0x4005CD);
            var rel = Given_rel(0x600910, sym: 3, type: x86_64Rt.R_X86_64_GLOB_DAT);

            Given_Relocator();
            Given_Context();

            context.Update(rel, sym);
            var (addr, _) = relocator.RelocateEntry(context, rel, sym);

            Assert.AreEqual(0x600910ul, addr!.Value.ToLinear());
            Assert.IsTrue(context.TryReadUInt64(addr.Value, out ulong gotValue));
            Assert.AreEqual(0x4005CDul, gotValue);
            Assert.IsTrue(program.ImportReferences.TryGetValue(addr.Value, out var impref));
            Assert.AreEqual("main", impref.EntryName);
            Assert.AreEqual(SymbolType.Procedure, impref.SymbolType);
        }

        [Test]
        public void ElfRel_x86_64_JumpSlot_UndefinedSymbolPreservesGotEntry()
        {
            var gotWriter = Given_section(".got.plt", 0x600940, 0x20);
            gotWriter.WriteLeUInt64(0x4021F6);
            // Undefined external symbol with non-zero canonical PLT address
            var sym = Given_symbol(2, "free", ElfSymbolType.STT_FUNC, ElfSection.SHN_UNDEF, 0x4021F0);
            var rel = Given_rel(0x600940, sym: 2, type: x86_64Rt.R_X86_64_JUMP_SLOT);

            Given_Relocator();
            Given_Context();

            context.Update(rel, sym);
            var (addr, _) = relocator.RelocateEntry(context, rel, sym);

            Assert.AreEqual(0x600940ul, addr!.Value.ToLinear());
            Assert.IsTrue(context.TryReadUInt64(addr.Value, out ulong gotValue));
            Assert.AreEqual(0x4021F6ul, gotValue);
            Assert.IsTrue(program.ImportReferences.TryGetValue(addr.Value, out var impref));
            Assert.AreEqual("free", impref.EntryName);
            Assert.AreEqual(SymbolType.ExternalProcedure, impref.SymbolType);
        }
    }
}
