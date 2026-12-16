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
}