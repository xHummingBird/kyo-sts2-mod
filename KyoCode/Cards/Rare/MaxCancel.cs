using System.Collections.Generic;
using System.Linq;
using Kyo.KyoCode.Extensions;
using Kyo.KyoCode.Mechanics;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Random;

namespace Kyo.KyoCode.Cards.Rare;

public class MaxCancel() : KyoCard(
    1,
    CardType.Skill,
    CardRarity.Rare,
    TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        KyoStaticHoverTips.ComboFinisher
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        // SELECT EXACTLY 1 CARD
        List<CardModel> selectedCards =
            (await CardSelectCmd.FromHand(
                prefs: new CardSelectorPrefs(
                    SelectionScreenPrompt,
                    1,
                    1),
                context: choiceContext,
                player: Owner,
                filter: null,
                source: this))
            .ToList();

        foreach (CardModel selected in selectedCards)
        {
            await CardCmd.Exhaust(
                choiceContext,
                selected);
        }

        // RANDOM FINISHER POOL
        IReadOnlyList<CardModel> pool =
            Owner.Character.CardPool
                .GetUnlockedCards(
                    Owner.UnlockState,
                    Owner.RunState.CardMultiplayerConstraint)
                .Where(card => card is IFinisher)
                .Where(card =>
                    card.Rarity != CardRarity.Basic &&
                    card.Rarity != CardRarity.Ancient &&
                    card.Rarity != CardRarity.Token)
                .ToList();

        if (pool.Count == 0)
            return;

        Rng rng =
            Owner.RunState.Rng.CombatCardGeneration;

        CardModel finisher =
            CardFactory.GetDistinctForCombat(
                Owner,
                pool,
                1,
                rng).First();

        // UPGRADE GENERATED FINISHER
        if (IsUpgraded)
        {
            CardCmd.Upgrade(finisher);
        }

        // FREE ENERGY + POWER GAUGE THIS TURN
        finisher.SetToFreeThisTurn();

        // ADD TO HAND
        await CardPileCmd.AddGeneratedCardToCombat(
            finisher,
            PileType.Hand,
            Owner);
    }
}
