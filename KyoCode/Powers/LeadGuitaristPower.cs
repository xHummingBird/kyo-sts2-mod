using MegaCrit.Sts2.Core.Entities.Powers;

namespace Kyo.KyoCode.Powers;

public class LeadGuitaristPower : KyoPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;
}