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

using Reko.Core.Machine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reko.Arch.Hp.Hp3000;

public class Hp3000Instruction : MachineInstruction
{
    public Mnemonic Mnemonic { get; set; }
    public Mnemonic AlternateMnemonic { get; set; }
    public override int MnemonicAsInteger => (int) Mnemonic;

    public override string MnemonicAsString => Mnemonic.ToString();

    public bool IsXSet { get; set; }
    public bool IsImmediate { get; internal set; }

    protected override void DoRender(MachineInstructionRenderer renderer, MachineInstructionRendererOptions options)
    {
        RenderMnemonic(Mnemonic, renderer, options);
        if (AlternateMnemonic != Mnemonic.Invalid)
        {
            renderer.WriteString(", ");
            RenderMnemonic(AlternateMnemonic, renderer, options);
            return;
        };
        RenderOperands(renderer, options);
    }

    private static void RenderMnemonic(Mnemonic mnemonic, MachineInstructionRenderer renderer, MachineInstructionRendererOptions options)
    {
        renderer.WriteMnemonic(mnemonic.ToString());
    }
}
