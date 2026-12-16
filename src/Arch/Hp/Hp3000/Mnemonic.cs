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

using Reko.Core.Hll.C;
using Reko.Core.Machine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Reko.Arch.Hp.Hp3000;

public enum Mnemonic
{
    Invalid,
    nyi,

    adbx,
    add,
    addi,
    adxa,
    adxb,
    alt,
    and,
    asl,
    asr,
    bcy,
    bncy,
    bnov,
    bov,
    bre,
    bro,
    btst,
    cab,
    cmp,
    cmpi,
    cmpn,
    cprb,
    csl,
    csr,
    dabz,
    dadd,
    dasl,
    dasr,
    dcmp,
    dcsl,
    dcsr,
    ddel,
    ddup,
    deca,
    decb,
    decx,
    del,
    delb,
    dflt,
    div,
    divi,
    divl,
    dlsl,
    dlsr,
    dneg,
    dpf,
    dsub,
    dtst,
    dup,
    dxbz,
    dxch,
    dzro,
    exf,
    fadd,
    fcmp,
    fdiv,
    fixr,
    fixt,
    flt,
    fmpy,
    fneg,
    fsub,
    iabz,
    inca,
    incb,
    incx,
    ixbz,
    ladd,
    lcmp,
    ldbx,
    ldi,
    ldiv,
    ldni,
    ldxi,
    ldxn,
    lmpy,
    load,
    lsl,
    lsr,
    lsub,
    mnemonic,
    mpy,
    mpyi,
    mpyl,
    neg,
    nop,
    not,
    or,
    pshr,
    qasl,
    qasr,
    scan,
    setr,
    stax,
    stbx,
    sub,
    subi,
    tasl,
    tasr,
    tbc,
    tcbc,
    test,
    tnsl,
    trbc,
    tsbc,
    xax,
    xbx,
    xch,
    xor,
    zero,
    zrob,
    zrox,
    adax,
    ldxb,
    stor,
}
