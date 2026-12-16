using Reko.Core;
using Reko.Core.Machine;
using Reko.Core.Types;

namespace Reko.Arch.Hp.Hp3000;

public class RegisterSetOperand : AbstractMachineOperand
{
    private readonly RegisterStorage[] regs;
    private readonly uint registerSet;

    public RegisterSetOperand(RegisterStorage[] regs, uint registerSet) : base(PrimitiveType.Word16)
    {
        this.regs = regs;
        this.registerSet = registerSet;
    }

    protected override void DoRender(MachineInstructionRenderer renderer, MachineInstructionRendererOptions options)
    {
        string sep = "";
        for (int i = 0; i < regs.Length; i++)
        {
            if ((registerSet & (1u << i)) != 0)
            {
                renderer.WriteString(sep);
                renderer.WriteString(regs[i].Name);
                sep = ",";
            }
        }
    }
}