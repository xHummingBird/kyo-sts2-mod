using System.Collections.Generic;
using Kyo.KyoCode.Mechanics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Kyo.KyoCode.Cards.Rare;

public class Overdrive() : KyoCard(
    0,
    CardType.Skill,
    CardRarity.Rare,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new EnergyVar(2),
        new IntVar("PowerGauge", 2)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await PlayerCmd.GainEnergy(
            DynamicVars.Energy.IntValue,
            Owner);

        await PowerGaugeManager.GainPowerGaugeAsync(
            Owner,
            DynamicVars["PowerGauge"].IntValue);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["PowerGauge"].UpgradeValueBy(1);
    }
}