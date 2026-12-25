using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using Kyo.KyoCode.Extensions;
using Kyo.KyoCode.Mechanics;
using Kyo.KyoCode.Relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.ValueProps;

namespace Kyo.KyoCode.Cards.Rare;

public class RedKick() : KyoCard(
    1,
    CardType.Attack,
    CardRarity.Rare,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(11m, ValueProp.Move),
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        KyoStaticHoverTips.ComboFinisher,
        HoverTipFactory.FromKeyword(CardKeyword.Retain)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var creature = Owner.Creature;

        // BODY GA
        var relic = Owner.Relics
            .OfType<KyoRelicBase>()
            .FirstOrDefault();

        if (relic != null && relic.BodyGa == 1)
        {
            AudioHelper.PlayRandomBodyGa2();
            relic.BodyGa = 0;
        }
        else AudioHelper.PlayRandomPhrase();

        // ATTACK ANIMATION
        if (Owner.Character is Character.Kyo kyo &&
            play.Target != null)
        {
            // Force dash even when already in range.
            Task dash = kyo.KyoDashTo(
                creature,
                play.Target,
                durationSeconds: 0.25f,
                distance: 200f,
                forceMove: true,
                forceLeftSide: true,
                overrideAnim: "red_kick");

            // Immediate kick sound.
            SfxCmd.Play("res://Kyo/sounds/kick.ogg", 0.7f);

            // Immediate hit VFX.
            kyo.PlayVfxOnTarget(
                play.Target,
                "res://Kyo/scenes/vfx.tscn",
                "hit");

            // Deal damage immediately.
            await CommonActions.CardAttack(this, play)
                .WithNoAttackerAnim()
                .Execute(choiceContext);

            // Wait for the forced dash to finish.
            await dash;
        }
        else
        {
            await CommonActions.CardAttack(
                    this,
                    play,
                    hitCount: 1)
                .Execute(choiceContext);
        }

        // GENERATE RANDOM FINISHER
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
                rng)
            .First();

        if (IsUpgraded)
        {
            CardCmd.Upgrade(finisher);
        }

        CardCmd.ApplyKeyword(
            finisher,
            CardKeyword.Exhaust);

        await CardPileCmd.AddGeneratedCardToCombat(
            finisher,
            PileType.Hand,
            Owner);
    }
}
