using System.Collections.Generic;
using System.Threading.Tasks;
using Kyo.KyoCode.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Kyo.KyoCode.Relics;

public sealed class CloneDnaSample : KyoRelic
{
    public override RelicRarity Rarity => RelicRarity.Common;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<BurnPower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<BurnPower>(1m)
    ];

    public override decimal ModifyPowerAmountGivenAdditive(
        PowerModel power,
        Creature giver,
        decimal amount,
        Creature? target,
        CardModel? cardSource)
    {
        if (power is not BurnPower)
            return 0m;

        if (giver != Owner.Creature)
            return 0m;

        return DynamicVars["BurnPower"].BaseValue;
    }

    public override Task AfterModifyingPowerAmountGiven(
        PowerModel power)
    {
        Flash();
        return Task.CompletedTask;
    }
}