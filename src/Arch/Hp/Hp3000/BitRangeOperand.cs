using Reko.Core.Lib;
using Reko.Core.Machine;
using Reko.Core.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reko.Arch.Hp.Hp3000;

public class BitRangeOperand : AbstractMachineOperand
{
    public BitRangeOperand(BitRange range) : base(PrimitiveType.Word16)
    {
        this.Range = range;
    }

    public BitRange Range { get; }

    protected override void DoRender(MachineInstructionRenderer renderer, MachineInstructionRendererOptions options)
    {
        renderer.WriteString(Range.ToString());
    }
}
