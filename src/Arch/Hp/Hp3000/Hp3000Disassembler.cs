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
using Reko.Core.Expressions;
using Reko.Core.Lib;
using Reko.Core.Machine;
using Reko.Core.Memory;
using Reko.Core.Services;
using System;
using System.Collections.Generic;

namespace Reko.Arch.Hp.Hp3000;

public class Hp3000Disassembler : DisassemblerBase<Hp3000Instruction, Mnemonic>
{
    private static readonly MaskDecoder<Hp3000Disassembler, Mnemonic, Hp3000Instruction> rootDecoder;
    private static readonly OpInfo[] mpopcode;
    private static readonly Bitfield bf0_5 = new Bitfield(0, 5);
    private static readonly Bitfield bf0_6 = new Bitfield(0, 6);
    private static readonly Bitfield bf0_7 = new Bitfield(0, 7);
    private static readonly Bitfield bf0_8 = new Bitfield(0, 8);
    private static readonly Bitfield bf5_4 = new Bitfield(5, 4);
    private static readonly Bitfield bf6_4 = new Bitfield(6, 4);

    private readonly Hp3000Architecture arch;
    private readonly EndianImageReader rdr;
    private readonly List<MachineOperand> ops;
    private Address addr;
    private Mnemonic mnemonic;
    private Mnemonic altMnemonic;
    private bool isXset;
    private bool isImmediate;

    public Hp3000Disassembler(Hp3000Architecture arch, EndianImageReader rdr)
    {
        this.arch = arch;
        this.rdr = rdr;
        this.ops = [];
    }

    public override Hp3000Instruction CreateInvalidInstruction()
    {
        return new Hp3000Instruction
        {
            InstructionClass = InstrClass.Invalid,
            Mnemonic = Mnemonic.Invalid,
        };
    }

    public override Hp3000Instruction? DisassembleInstruction()
    {
        this.addr = rdr.Address;
        if (!rdr.TryReadBeUInt16(out ushort uInstr))
            return null;
        this.mnemonic = Mnemonic.Invalid;
        this.altMnemonic = Mnemonic.Invalid;
        var instr = rootDecoder.Decode(uInstr, this);
        ops.Clear();
        this.isXset = false;
        this.isImmediate = false;
        instr.Address = addr;
        instr.Length = (int) (rdr.Address - addr);
        return instr;
    }

    public override Hp3000Instruction MakeInstruction(InstrClass iclass, Mnemonic mnemonic)
    {
        var instr = new Hp3000Instruction
        {
            InstructionClass = iclass,
            Mnemonic = this.mnemonic != Mnemonic.Invalid ? this.mnemonic : mnemonic,
            AlternateMnemonic = altMnemonic,
            IsXSet = isXset,
            IsImmediate = isImmediate,
            Operands = ops.ToArray(),
        };
        return instr;
    }

    public override Hp3000Instruction NotYetImplemented(string message)
    {
        var testSvc = arch.Services.GetService<ITestGenerationService>();
        testSvc?.ReportMissingDecoder("Hp3000Dis", this.addr, rdr, message);
        return CreateInvalidInstruction();
    }

    private static Mutator<Hp3000Disassembler> StackOp(int bitpos, Action<Hp3000Disassembler, Mnemonic> setter)
    {
        var field = new Bitfield(bitpos, 6);
        return (u, d) =>
        {
            var op = field.Read(u);
            setter(d, mpopcode[op].Mnemonic);
            return true;
        };
    }

    private static bool X11(uint uInstr, Hp3000Disassembler dasm)
    {
        var bit = (uInstr >> 11) & 1;
        dasm.isXset = bit != 0;
        return true;
    }

    private static bool I(uint uInstr, Hp3000Disassembler dasm)
    {
        var bit = (uInstr >> 11) & 1;
        dasm.isImmediate = bit != 0;
        return true;
    }

    private static bool I10(uint uInstr, Hp3000Disassembler dasm)
    {
        var bit = (uInstr >> 10) & 1;
        dasm.isImmediate = bit != 0;
        return true;
    }

    private static Mutator<Hp3000Disassembler> imm(int bitpos, int bitsize)
    {
        var field = new Bitfield(bitpos, bitsize);
        return (u, d) =>
        {
            var imm = field.Read(u);
            d.ops.Add(Constant.Word16((ushort) imm));
            return true;
        };
    }
    private static readonly Mutator<Hp3000Disassembler> imm0_2 = imm(0, 2);
    private static readonly Mutator<Hp3000Disassembler> imm0_3 = imm(0, 3);
    private static readonly Mutator<Hp3000Disassembler> imm0_6 = imm(0, 6);
    private static readonly Mutator<Hp3000Disassembler> imm0_8 = imm(0, 8);

    private static Mutator<Hp3000Disassembler> pc_displacement(Bitfield bf)
    {
        return (u, d) =>
        {
            var disp = bf.ReadSigned(u);
            if (Bits.IsBitSet(u, bf.Position+bf.Length))
                disp |= -(1 << bf.Length);
            d.ops.Add(d.addr + disp);
            return true;
        };
    }

    private static readonly Mutator<Hp3000Disassembler> disp0_6 = pc_displacement(bf0_5);
    private static readonly Mutator<Hp3000Disassembler> disp0_8 = pc_displacement(bf0_8);

    private static Mutator<Hp3000Disassembler> p_disp(int sign)
    {
        return (u, d) =>
        {
            var disp = (int) bf0_8.Read(u);
            d.ops.Add(d.addr + sign * disp);
            return true;
        };
    }

    private static bool zero0_6(uint uInstr, Hp3000Disassembler dasm)
    {
        var zeros = bf0_6.ReadSigned(uInstr);
        return zeros == 0;
    }

    private static bool flagbits(uint uInstr, Hp3000Disassembler dasm)
    {
        var bits = bf0_8.Read(uInstr);
        dasm.ops.Add(Constant.Word16((ushort) bits));
        return true;
    }

    private static bool mode_disp(uint uInstr, Hp3000Disassembler dasm)
    {
        var uMode = bf6_4.Read(uInstr);
        var (baseReg, sign, bf) = modes[uMode];
        var displacement = sign * (int) bf0_8.Read(uInstr);
        var mem = new MemoryOperand(baseReg, displacement);
        dasm.ops.Add(mem);
        return true;
    }

    private static bool mode_disp9(uint uInstr, Hp3000Disassembler dasm)
    {
        var uMode = bf5_4.Read(uInstr);
        var (baseReg, sign, bf) = modes[uMode];
        var displacement = sign * (int) bf0_7.Read(uInstr);
        var mem = new MemoryOperand(baseReg, displacement);
        dasm.ops.Add(mem);
        return true;
    }



    private static (RegisterStorage, int, Bitfield)[] modes =
    [
        (Registers.P, 1, bf0_8),
        (Registers.P, 1, bf0_8),
        (Registers.P, 1, bf0_8),
        (Registers.P, 1, bf0_8),

        (Registers.P, -1, bf0_8),
        (Registers.P, -1, bf0_8),
        (Registers.P, -1, bf0_8),
        (Registers.P, -1, bf0_8),

        (Registers.DB, 1, bf0_8),
        (Registers.DB, 1, bf0_8),
        (Registers.DB, 1, bf0_8),
        (Registers.DB, 1, bf0_8),

        (Registers.Q, 1, bf0_7),
        (Registers.Q, 1, bf0_7),
        (Registers.Q, -1, bf0_6),
        (Registers.S, -1, bf0_6),
    ];



    private static bool bitrange(uint uInstr, Hp3000Disassembler dasm)
    {
        var bits = bf0_8.Read(uInstr);
        if (bits > 15)
            return false;
        dasm.ops.Add(Constant.Word16((ushort) bits));
        return true;
    }

    private static bool B(uint uInstr, Hp3000Disassembler dasm)
    {
        var isPb = Bits.IsBitSet(uInstr, 4);
        if (isPb)
            dasm.ops.Add(Registers.PB);
        return true;
    }

    private static bool nau(uint uInstr, Hp3000Disassembler dasm)
    {
        dasm.NotYetImplemented("nau");
        return false;
    }

    private static InstrDecoder<Hp3000Disassembler, Mnemonic, Hp3000Instruction> Instr(
        Mnemonic mnemonic,
        InstrClass iclass,
        int stackDelta,
        params Mutator<Hp3000Disassembler>[] mutators)
    {
        return new InstrDecoder<Hp3000Disassembler, Mnemonic, Hp3000Instruction>(iclass, mnemonic, mutators);
    }

    private static Decoder<Hp3000Disassembler, Mnemonic, Hp3000Instruction> Instr(
        Mnemonic mnemonic,
        int stackDelta,
        params Mutator<Hp3000Disassembler>[] mutators)
    {
        return new InstrDecoder<Hp3000Disassembler, Mnemonic, Hp3000Instruction>(InstrClass.Linear, mnemonic, mutators);
    }


    static Hp3000Disassembler()
    {
        var invalid = Instr(Mnemonic.Invalid, InstrClass.Invalid, 0);
        var nyi = Instr(Mnemonic.nyi, InstrClass.Invalid, 0);
        mpopcode = [
            new (Mnemonic.nop, 0),
            new (Mnemonic.delb, -1),
            new (Mnemonic.ddel, -2),
            new (Mnemonic.zrox, 0),

            new (Mnemonic.incx, 0),
            new (Mnemonic.decx, 0),
            new (Mnemonic.zero, 1),
            new (Mnemonic.dzro, 2),

            // 0o010
            new (Mnemonic.dcmp, -4),
            new (Mnemonic.dadd, -2),
            new (Mnemonic.dsub, -2),
            new (Mnemonic.mpyl, 0),

            new (Mnemonic.divl, -1),
            new (Mnemonic.dneg, 0),
            new (Mnemonic.dxch, 0),
            new (Mnemonic.cmp, -2),

            // 0o020
            new (Mnemonic.add, -1),
            new (Mnemonic.sub, -1),
            new (Mnemonic.mpy, -1),
            new (Mnemonic.div, 0),

            new (Mnemonic.neg, 0),
            new (Mnemonic.test, 0),
            new (Mnemonic.stbx, 0),
            new (Mnemonic.dtst, 0),

            // 0o030
            new (Mnemonic.dflt, 0),
            new (Mnemonic.btst, 0),
            new (Mnemonic.xch, 0),
            new (Mnemonic.inca, 0),

            new (Mnemonic.deca, 0),
            new (Mnemonic.xax, 0),
            new (Mnemonic.adax, -1),
            new (Mnemonic.adxa, 0),

            // 0o040
            new (Mnemonic.del, -1),
            new (Mnemonic.zrob, 0),
            new (Mnemonic.ldbx, 0),
            new (Mnemonic.stax, -1),

            new (Mnemonic.ldxb, 0),
            new (Mnemonic.dup, 1),
            new (Mnemonic.ddup, 2),
            new (Mnemonic.flt, 1),

            // 0o050
            new (Mnemonic.fcmp, -4),
            new (Mnemonic.fadd, -2),
            new (Mnemonic.fsub, -2),
            new (Mnemonic.fmpy, -2),
            new (Mnemonic.fdiv, -2),
            new (Mnemonic.fneg, 0),
            new (Mnemonic.cab, 0),
            new (Mnemonic.lcmp, -2),

            // 0o060
            new (Mnemonic.ladd, -1),
            new (Mnemonic.lsub, -1),
            new (Mnemonic.lmpy, -1),
            new (Mnemonic.ldiv, -1),
            new (Mnemonic.not, 0),
            new (Mnemonic.or, -1),
            new (Mnemonic.xor, -1),
            new (Mnemonic.and, -1),

            // 0o070
            new (Mnemonic.fixr, 0),
            new (Mnemonic.fixt, 0),
            new (Mnemonic.nyi, 0),
            new (Mnemonic.incb, 0),
            new (Mnemonic.decb, 0),
            new (Mnemonic.xbx, 0),
            new (Mnemonic.adbx, 0),
            new (Mnemonic.adxb, 0)
        ];
        var decode01 = Sparse(6, 5, "  01", invalid,
            (0x00, Instr(Mnemonic.asl, 0, X11, imm0_6)),
            (0x01, Instr(Mnemonic.asr, X11, imm0_6)),
            (0x02, Instr(Mnemonic.lsl, X11, imm0_6)),
            (0x03, Instr(Mnemonic.lsr, X11, imm0_6)),
            (0x04, Instr(Mnemonic.csl, X11, imm0_6)),
            (0x05, Instr(Mnemonic.csr, X11, imm0_6)),
            (0x06, Instr(Mnemonic.scan, 0,X11, zero0_6)),
            (0x07, Instr(Mnemonic.iabz, I, disp0_6)),
            (0x08, Instr(Mnemonic.tasl, I, imm0_6)),
            (0x09, Instr(Mnemonic.tasr, I, imm0_6)),
            (0x0A, Instr(Mnemonic.ixbz, I, disp0_6)),
            (0x0B, Instr(Mnemonic.dxbz, I, disp0_6)),
            (0x0C, Instr(Mnemonic.bcy, I, disp0_6)),
            (0x0D, Instr(Mnemonic.bncy, I, disp0_6)),
            (0x0E, Instr(Mnemonic.tnsl, 0, X11, zero0_6)),
            (0x0F, Mask(11, 1, "  0F",
                Instr(Mnemonic.qasl, 0, X11, zero0_6),
                Instr(Mnemonic.qasr, 0, X11, zero0_6))),

            (0x10, Instr(Mnemonic.dasl, X11, imm0_6)),
            (0x11, Instr(Mnemonic.dasr, X11, imm0_6)),
            (0x12, Instr(Mnemonic.dlsl, X11, imm0_6)),
            (0x13, Instr(Mnemonic.dlsr, X11, imm0_6)),
            (0x14, Instr(Mnemonic.dcsl, X11, imm0_6)),
            (0x15, Instr(Mnemonic.dcsr, X11, imm0_6)),
            (0x16, Instr(Mnemonic.cprb, I, disp0_6)),
            (0x17, Instr(Mnemonic.dabz, I, disp0_6)),
            (0x18, Instr(Mnemonic.bov, I, disp0_6)),
            (0x19, Instr(Mnemonic.bnov, I, disp0_6)),
            (0x1A, Instr(Mnemonic.tbc, I, imm0_6)),
            (0x1B, Instr(Mnemonic.trbc, I, imm0_6)),
            (0x1C, Instr(Mnemonic.tsbc, I, imm0_6)),
            (0x1D, Instr(Mnemonic.tcbc, I, imm0_6)),
            (0x1E, Instr(Mnemonic.bro, I, disp0_6)),
            (0x1F, Instr(Mnemonic.bre, I, disp0_6))
            );

        var decode02_00 = Mask(5, 3, "  00",
            Instr(Mnemonic.move, 0, B, imm0_2),
            Instr(Mnemonic.mvb, 0, B, imm0_2),
            Mask(4, 2, "  02",
                Instr(Mnemonic.mvbl, 0, imm0_2),
                Instr(Mnemonic.mabs, 0, imm0_3),
                Instr(Mnemonic.scw, 0, imm0_2),
                Instr(Mnemonic.mtds, 0, imm0_3)),
            Mask(4, 2, "  03",
                Instr(Mnemonic.mvlb, 0, imm0_2),
                Instr(Mnemonic.mds, 0, imm0_3),
                Instr(Mnemonic.scu, 0, imm0_2),
                Instr(Mnemonic.mfds, 0, imm0_3)),

            Instr(Mnemonic.mvbw, 0, nau, imm0_2),
            Instr(Mnemonic.cmpb, 0, B, imm0_2),
            Mask(4, 1, 0, 1, "  06",
                Instr(Mnemonic.rsw, 0),
                Instr(Mnemonic.llsh, 0),
                Instr(Mnemonic.plda, 0),
                Instr(Mnemonic.psta, 0)),
            Mask(4, 1, "  07",
                Mask(0, 2, "  0",
                    Instr(Mnemonic.lsea, 0),
                    Instr(Mnemonic.ssea, 0),
                    Instr(Mnemonic.ldea, 0),
                    Instr(Mnemonic.sdea, 0)),
                Mask(0, 2, "  1",
                    Instr(Mnemonic.ixit, 0),
                    Instr(Mnemonic.@lock, 0),
                    Instr(Mnemonic.pcn, 0),
                    Instr(Mnemonic.unlk, 0))));
        var decode02_01 = invalid;

        var decode02 = Mask(8, 4, "  02",
            decode02_00,
            Sparse(0, 8, " 01", invalid,
                (0x78, Instr(Mnemonic.dmul, -2)),
                (0x79, Instr(Mnemonic.ddiv, -2))),
            Instr(Mnemonic.ldi, 1, imm0_8),
            Instr(Mnemonic.ldxi, 0, imm0_8),
            Instr(Mnemonic.cmpi, -1, imm0_8),
            Instr(Mnemonic.addi, 0, imm0_8),
            Instr(Mnemonic.subi, 0, imm0_8),
            Instr(Mnemonic.mpyi, 0, imm0_8),

            Instr(Mnemonic.divi, 0, imm0_8),
            Instr(Mnemonic.pshr, 0, flagbits),
            Instr(Mnemonic.ldni, 1, imm0_8),
            Instr(Mnemonic.ldxn, 0, imm0_8),
            Instr(Mnemonic.cmpn, -1, imm0_8),
            Instr(Mnemonic.exf, 0, bitrange),
            Instr(Mnemonic.dpf, 0, bitrange),
            Instr(Mnemonic.setr, 0, flagbits));

        var decode03_00 = nyi;

        var decode03 = Mask(8, 4, "  03",
            decode03_00,
            Instr(Mnemonic.scal, imm0_8),
            Instr(Mnemonic.pcal, imm0_8),
            Instr(Mnemonic.exit, imm0_8),

            Instr(Mnemonic.sxit, imm0_8),
            Instr(Mnemonic.adxi, imm0_8),
            Instr(Mnemonic.sbxi, imm0_8),
            Instr(Mnemonic.llbl, imm0_8),

            Instr(Mnemonic.ldpp, p_disp(1)),
            Instr(Mnemonic.ldpn, p_disp(-1)),
            Instr(Mnemonic.adds, imm0_8),
            Instr(Mnemonic.subs, imm0_8),

            invalid,
            Instr(Mnemonic.ori, imm0_8),
            Instr(Mnemonic.xori, imm0_8),
            Instr(Mnemonic.andi, imm0_8));

        rootDecoder = Mask(12, 4, "HP3000",
            Instr(
                Mnemonic.nop,
                StackOp(6, (d, m) => d.mnemonic = m),
                StackOp(0, (d, m) => d.altMnemonic = m)),
            decode01,
            decode02,
            decode03,

            Instr(Mnemonic.load, 1, X11, I10, mode_disp),
            Mask(9, 3, "  05",
                Instr(Mnemonic.tba, disp0_8),
                Instr(Mnemonic.stor, -1, X11, I10, mode_disp),
                Instr(Mnemonic.mtba, disp0_8),
                Instr(Mnemonic.stor, -1, X11, I10, mode_disp),

                Instr(Mnemonic.tbx, disp0_8),
                Instr(Mnemonic.stor, -1, X11, I10, mode_disp),
                Instr(Mnemonic.mtbx, disp0_8),
                Instr(Mnemonic.stor, -1, X11, I10, mode_disp)),
            Instr(Mnemonic.cmpm, 1, X11, I10, mode_disp),
            Instr(Mnemonic.addm, 1, X11, I10, mode_disp),

            Instr(Mnemonic.subm, 1, X11, I10, mode_disp),
            Instr(Mnemonic.mpym, 1, X11, I10, mode_disp),
            Mask(9, 1, "  12",
                Instr(Mnemonic.decm, 1, X11, I10, mode_disp9),
                Instr(Mnemonic.incm, 1, X11, I10, mode_disp9)),
            Instr(Mnemonic.ldx, 1, X11, I10, mode_disp),

            Mask(9, 2, "  14",
                Instr(Mnemonic.br, InstrClass.Jump, 0, disp0_8),
                Instr(Mnemonic.br, InstrClass.Jump, 0, mode_disp9),
                Instr(Mnemonic.br, InstrClass.Jump, 0, disp0_8),
                Instr(Mnemonic.bcc, InstrClass.CondJump, 0, disp0_8)),
            Mask(9, 1, "  15",
                Instr(Mnemonic.ldb, 2, X11, I10, mode_disp9),
                Instr(Mnemonic.ldd, 2, X11, I10, mode_disp9)),
            Mask(9, 1, "  16",
                Instr(Mnemonic.stb, -1, X11, I10, mode_disp9),
                Instr(Mnemonic.std, -1, X11, I10, mode_disp9)),
            Instr(Mnemonic.lra, 0, X11, I10, mode_disp));
    }

    private struct OpInfo
    {
        public int StackDelta;
        public Mnemonic Mnemonic;

        public OpInfo(Mnemonic mnemonic, int stackDelta)
        {
            Mnemonic = mnemonic;
            StackDelta = stackDelta;
        }
    }
}
