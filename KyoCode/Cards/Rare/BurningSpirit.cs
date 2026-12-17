using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Kyo.KyoCode.Cards;
using Kyo.KyoCode.Mechanics;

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

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(3m, ValueProp.Move)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        int spent = CustomResources<PowerGauge>.AmountSpent(play);
        if (spent <= 0)
            return;

        for (int i = 0; i < spent; i++)
        {
            await CommonActions.CardAttack(this, play)
                .WithHitFx(null)
                .Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}
