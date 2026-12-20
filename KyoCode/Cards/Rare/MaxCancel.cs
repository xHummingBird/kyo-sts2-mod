using System.Linq;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Kyo.KyoCode.Cards;
using Kyo.KyoCode.Extensions;
using Kyo.KyoCode.Mechanics;

namespace Kyo.KyoCode.Cards.Rare;

public class MaxCancel() : KyoCard(
    1,
    CardType.Skill,
    CardRarity.Rare,
    TargetType.Self
)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        KyoStaticHoverTips.ComboFinisher
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var toExhaust = (await CardSelectCmd.FromHand(
            prefs: new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 1),
            context: choiceContext,
            player: Owner,
            filter: null,
            source: this)).FirstOrDefault();

        if (toExhaust != null)
            await CardCmd.Exhaust(choiceContext, toExhaust);

        var finishers = Owner.Character.CardPool
            .GetUnlockedCards(Owner.UnlockState, Owner.RunState.CardMultiplayerConstraint)
            .Where(c => c is IFinisher)
            .ToList();

        var finisher = CardFactory.GetDistinctForCombat(
            Owner,
            finishers,
            1,
            Owner.RunState.Rng.CombatCardGeneration).FirstOrDefault();

        if (finisher == null)
            return;

        CardCmd.Upgrade(finisher);
        finisher.SetToFreeThisTurn();
        await CardPileCmd.AddGeneratedCardToCombat(finisher, PileType.Hand, Owner);
    }
}
