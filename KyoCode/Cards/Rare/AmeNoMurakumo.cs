using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Kyo.KyoCode.Extensions;
using Kyo.KyoCode.Mechanics;
using Kyo.KyoCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;

namespace Kyo.KyoCode.Cards.Rare;

public class AmeNoMurakumo : KyoCard
{
    public AmeNoMurakumo() : base(
        0,
        CardType.Attack,
        CardRarity.Rare,
        TargetType.AllEnemies)
    {
        CustomResources<PowerGauge>.SetXCost(this);
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(0m),
        new ExtraDamageVar(6m),
        new CalculationExtraVar(2m),

        new CalculatedDamageVar(ValueProp.Move)
            .WithMultiplier(
                (CardModel card, Creature? target) =>
                    PowerGaugeManager.GetPowerGauge(card.Owner)),

        new CalculatedHitCountVar("CalculatedBurn")
            .WithMultiplier(
                (CardModel card, Creature? target) =>
                    PowerGaugeManager.GetPowerGauge(card.Owner)),

        new PowerVar<BurnPower>(2m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<BurnPower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var creature = Owner.Creature;

        int x =
            CustomResources<PowerGauge>.AmountSpent(play);

        if (Owner.Character is Character.Kyo kyo)
        {
            var timer = Stopwatch.StartNew();

            // =====================================================
            // 0MS: VOICE AND ANIMATION
            // =====================================================

            AudioHelper.PlayRandomMoero();

            kyo.PlayAnimation(
                creature,
                "ama");

            // =====================================================
            // 600MS: AMA VFX ON ALL ENEMIES
            // =====================================================

            await WaitUntil(timer, 600);

            foreach (var enemy in CombatState.HittableEnemies)
            {
                kyo.PlayVfxOnTarget(
                    enemy,
                    "res://Kyo/scenes/vfx.tscn",
                    "ama");
            }

            // =====================================================
            // 700MS: FIRE HIT SOUND
            // =====================================================

            await WaitUntil(timer, 700);

            SfxCmd.Play(
                "res://Kyo/sfx/fire_hit_big.ogg",
                0.6f);

            // =====================================================
            // 800MS: DAMAGE
            // =====================================================

            await WaitUntil(timer, 800);
        }

        if (x <= 0)
            return;

        // Actual values use Power Gauge spent, not the preview.
        decimal totalDamage =
            DynamicVars.ExtraDamage.BaseValue * x;

        decimal totalBurn =
            DynamicVars["BurnPower"].BaseValue * x;

        // =========================================================
        // DAMAGE ALL ENEMIES
        // =========================================================

        await DamageCmd.Attack(totalDamage)
            .WithValueProp(ValueProp.Move)
            .FromCard(this, play)
            .TargetingAllOpponents(CombatState)
            .WithNoAttackerAnim()
            .WithWaitBeforeHit(0f, 0f)
            .BeforeDamage(async () =>
            {
                var room = NCombatRoom.Instance;

                SfxCmd.Play(
                    "event:/sfx/characters/attack_fire");

                if (room != null)
                {
                    foreach (var target in CombatState.HittableEnemies)
                    {
                        var vfx =
                            NGroundFireVfx.Create(target);

                        if (vfx != null)
                        {
                            room.CombatVfxContainer
                                .AddChildSafely(vfx);
                        }
                    }
                }

                await Task.CompletedTask;
            })
            .Execute(choiceContext);

        // =========================================================
        // APPLY BURN
        // =========================================================

        await PowerCmd.Apply<BurnPower>(
            choiceContext,
            CombatState.HittableEnemies,
            totalBurn,
            creature,
            this);
    }

    private static async Task WaitUntil(
        Stopwatch timer,
        int milliseconds)
    {
        int remaining =
            milliseconds - (int)timer.ElapsedMilliseconds;

        if (remaining > 0)
            await Task.Delay(remaining);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.ExtraDamage.UpgradeValueBy(2m);

        DynamicVars.CalculationExtra.UpgradeValueBy(1m);

        DynamicVars["BurnPower"].UpgradeValueBy(1m);
    }
}