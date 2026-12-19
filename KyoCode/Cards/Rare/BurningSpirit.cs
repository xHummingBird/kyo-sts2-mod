using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using Kyo.KyoCode.Cards;
using Kyo.KyoCode.Mechanics;
using Kyo.KyoCode.Powers;

namespace Kyo.KyoCode.Cards.Rare;

public class BurningSpirit : KyoCard
{
    public BurningSpirit() : base(
        0,
        CardType.Skill,
        CardRarity.Rare,
        TargetType.AnyEnemy)
    {
        CustomResources<PowerGauge>.SetXCost(this);
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<BurningSpiritPower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        int spent = CustomResources<PowerGauge>.AmountSpent(play);
        if (spent <= 0)
            return;

        await PowerCmd.Apply<BurningSpiritPower>(
            choiceContext,
            Owner.Creature,
            spent,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}
