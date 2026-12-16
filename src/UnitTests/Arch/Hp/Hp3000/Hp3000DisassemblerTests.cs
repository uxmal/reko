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
using Reko.Arch.Dec;
using Reko.Arch.Dec.Memory;
using Reko.Arch.Hp;
using Reko.Arch.Hp.Hp3000;
using Reko.Core;
using Reko.Core.Hll.Pascal;
using Reko.Core.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reko.UnitTests.Arch.Hp.Hp3000;

public class Hp3000DisassemblerTests : DisassemblerTestBase<Hp3000Instruction>
{
    private readonly Hp3000Architecture arch;
    private readonly Address addr;

    public Hp3000DisassemblerTests()
    {
        this.arch = new Hp3000Architecture(CreateServiceContainer(), "hp3000", []);
        this.addr = Address.Ptr16(0x0100);
    }

    public void AssertCode(string sExpected, string sOctalBytes)
    {
        var words = OctalPattern.ToUInt16s(sOctalBytes, 6);
        var mem = new Word16MemoryArea(addr, words);
        var instr = Disassemble(mem);
        Assert.AreEqual(sExpected, instr.ToString());
    }

    public override IProcessorArchitecture Architecture => arch;

    public override Address LoadAddress => addr;

    [Test]
    public void Hp3000Dis_zero_nop()
    {
        AssertCode("zero, nop", "000600");
    }
}

/*
 * 
00114 041604 LOAD Q- 004            ; Load parameter
00115 022000 CMPI, 000              ; Test it for zero
00116 141503 BNE P+ 003             ; If not zero, branch to 00121
00117 021001 LOI, 001               ; If zero, load 1 as initial multiplicand
00120 140006 BR 006                 ; Branch to 00126 (to Exit loops)
00121 000600 ZERO, NOP              ; Save space for intermediate product
00122 041604 LOAD 0- 004            ; Load parameter
00123 023001 SUSI, 001              ; Decrement for use as new parameter
00124 031026 PCAL, 026              ; Recursive call
00125 111604 MPYM Q- 004            ; Multiply parameter by TOS
00126 051605 STOR Q- 005            ; Store this recursion's product
00127 031401 EXIT, 001              ; Save the product and exit
                             ; 
00130 000600 ZERO, NOP              ; Save space for final product
00131 021004 LOI, 004               ; Load initial actual parameter
00132 031026 PCAL, 026              ; Main program's call to the procedure
00133 051015 STOR DB 015            ; Save final product in global area
00134 031xxx PCAL, XXX              ; Return to system


















*/
