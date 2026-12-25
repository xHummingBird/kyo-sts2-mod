using System.Collections.Generic;
using Kyo.KyoCode.Mechanics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Kyo.KyoCode.Cards.Common;

public class SafeJump() : KyoCard(
    1,
    CardType.Skill,
    CardRarity.Common,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(2),
        new IntVar("PowerGauge", 1)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await CardPileCmd.Draw(
            choiceContext,
            DynamicVars.Cards.IntValue,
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