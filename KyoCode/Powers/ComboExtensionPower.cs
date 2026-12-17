using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Kyo.KyoCode.Mechanics;
using MegaCrit.Sts2.Core.Models;

namespace Kyo.KyoCode.Powers;

public class ComboExtensionPower : KyoPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (dealer != Owner)
            return 1m;

        if (!props.IsPoweredAttack())
            return 1m;

        if (cardSource is not IFinisher)
            return 1m;

        bool isCombo =
            Owner.HasPower<ComboStarterPower>() ||
            Owner.HasPower<ComboFollowUpPower>();

        if (!isCombo)
            return 1m;

        return 1m + Amount / 100m;
    }
}