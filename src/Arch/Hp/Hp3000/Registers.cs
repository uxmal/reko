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
using Reko.Core.Machine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Reko.Arch.Hp.Hp3000;

public static class Registers
{
    public static RegisterStorage SBank { get; }
    public static RegisterStorage DB { get; }
    public static RegisterStorage PB { get; }
    public static RegisterStorage DL { get; }
    public static RegisterStorage Z { get; }
    public static RegisterStorage Status { get; }
    public static RegisterStorage Index { get; }
    public static RegisterStorage Q { get; }
    public static RegisterStorage S { get; }

    /// <summary>
    /// Program counter
    /// </summary>
    public static RegisterStorage P { get; }
    public static RegisterBank RegisterBank { get; }

    static Registers()
    {
        var factory = new StorageFactory();
        SBank = factory.Reg16("SBank");
        DB = factory.Reg16("DB");
        PB = factory.Reg16("PB");
        DL = factory.Reg16("DL");
        Z = factory.Reg16("Z");
        Status = factory.Reg16("Status");
        Index = factory.Reg16("Index");
        Q = factory.Reg16("Q");
        S = factory.Reg16("S");
        P = factory.Reg16("P");
        RegisterBank = factory.MakeRegisterBank();
    }
}
