using Reko.Core;
using Reko.Core.Machine;
using Reko.Core.Types;

namespace Reko.Arch.Hp.Hp3000;

public class MemoryOperand : AbstractMachineOperand
{
    public MemoryOperand(RegisterStorage baseReg, int displacement)
        : base(PrimitiveType.Word16)
    {
        Base = baseReg;
        Displacement = displacement;
    }

    public RegisterStorage Base { get; }
    public int Displacement { get; }

    protected override void DoRender(MachineInstructionRenderer renderer, MachineInstructionRendererOptions options)
    {
        renderer.WriteString(this.Base.Name);
        int d = Displacement;
        if (d == 0)
            return;
        char sign;
        if (d >= 0)
        {
            sign = '+';
        }
        else
        {
            d = -d;
            sign = '-';
        }
        renderer.WriteChar(sign);
        renderer.WriteString(d.ToString());
    }
}
