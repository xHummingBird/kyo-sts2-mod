using Kyo.KyoCode.Extensions;
using Kyo.KyoCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Kyo.KyoCode.Cards.Uncommon;

public class FistOfTheKusanagi() : KyoCard(
    1,
    CardType.Power,
    CardRarity.Uncommon,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<FistOfTheKusanagiPower>(3)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        KyoStaticHoverTips.PowerGauge
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<FistOfTheKusanagiPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["FistOfTheKusanagiPower"].IntValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["FistOfTheKusanagiPower"].UpgradeValueBy(1);
    }
}