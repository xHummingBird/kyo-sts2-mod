using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Kyo.KyoCode.Cards;
using Kyo.KyoCode.Mechanics;

namespace Kyo.KyoCode.Cards.Rare;

public class HeirsResolve : KyoCard
{
    public HeirsResolve() : base(
        0,
        CardType.Skill,
        CardRarity.Rare,
        TargetType.Self)
    {
        CustomResources<PowerGauge>.SetCanonicalCost(this, 5);
    }
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        PowerGaugeManager.GainPowerGauge(Owner, PowerGaugeManager.MaxPowerGauge);
        await Task.CompletedTask;
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}
