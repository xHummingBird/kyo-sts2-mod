using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using Kyo.KyoCode.Extensions;
using Kyo.KyoCode.Relics;

namespace Kyo.KyoCode.Cards.Rare;

public class FlowState() : KyoCard(
    1,
    CardType.Power,
    CardRarity.Rare,
    TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        KyoStaticHoverTips.ComboHits,
        HoverTipFactory.FromPower<StrengthPower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var relic = Owner.Relics
            .OfType<KyoRelicBase>()
            .FirstOrDefault();

        if (relic == null)
            return;

        int strength = relic.StoredCombo / 10;
        strength += 2;
        if (strength <= 0)
            return;

        await PowerCmd.Apply<StrengthPower>(
            choiceContext,
            Owner.Creature,
            strength,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}