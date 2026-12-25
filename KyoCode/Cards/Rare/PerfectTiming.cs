using System.Collections.Generic;
using Kyo.KyoCode.Mechanics;
using Kyo.KyoCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Kyo.KyoCode.Cards.Rare;

public class PerfectTiming() : KyoCard(
    0,
    CardType.Skill,
    CardRarity.Rare,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new IntVar("PowerGauge", 1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<StrengthPower>(),
        HoverTipFactory.FromPower<DexterityPower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await PowerGaugeManager.GainPowerGaugeAsync(
            Owner,
            DynamicVars["PowerGauge"].IntValue);

        int amount = PowerGaugeManager.GetPowerGauge(Owner);

        if (amount <= 0)
            return;

        await PowerCmd.Apply<PerfectTimingStrengthPower>(
            choiceContext,
            Owner.Creature,
            amount,
            Owner.Creature,
            this);

        await PowerCmd.Apply<PerfectTimingDexterityPower>(
            choiceContext,
            Owner.Creature,
            amount,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["PowerGauge"].UpgradeValueBy(1);
    }
}