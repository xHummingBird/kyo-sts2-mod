using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using Kyo.KyoCode.Cards;
using Kyo.KyoCode.Mechanics;

namespace Kyo.KyoCode.Cards.Rare;

public class PerfectTiming() : KyoCard(
    0,
    CardType.Skill,
    CardRarity.Rare,
    TargetType.Self
)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Gauge", 1m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<StrengthPower>(),
        HoverTipFactory.FromPower<DexterityPower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        PowerGaugeManager.GainPowerGauge(Owner, (int)DynamicVars["Gauge"].BaseValue);

        int gauge = PowerGaugeManager.GetPowerGauge(Owner);
        if (gauge <= 0)
            return;

        await PowerCmd.Apply<TemporaryStrengthPower>(
            choiceContext,
            Owner.Creature,
            gauge,
            Owner.Creature,
            this);

        await PowerCmd.Apply<TemporaryDexterityPower>(
            choiceContext,
            Owner.Creature,
            gauge,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Gauge"].UpgradeValueBy(1m);
    }
}
