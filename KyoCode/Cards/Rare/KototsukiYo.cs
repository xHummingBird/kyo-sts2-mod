using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using Kyo.KyoCode.Extensions;
using Kyo.KyoCode.Mechanics;
using Kyo.KyoCode.Powers;
using Kyo.KyoCode.Relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;

namespace Kyo.KyoCode.Cards.Rare;

public class KototsukiYo : KyoCard, IFinisher
{
    public KototsukiYo() : base(
        0,
        CardType.Attack,
        CardRarity.Rare,
        TargetType.AnyEnemy)
    {
        CustomResources<PowerGauge>.SetCanonicalCost(this, 3);
    }

    protected override bool ShouldGlowGoldInternal =>
        KyoEnhancementManager.IsEnhanced(this);
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(8m, ValueProp.Move),
        new HitCountVar(2),
        new PowerVar<BurnPower>(5)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        KyoStaticHoverTips.ComboFinisher,
        HoverTipFactory.FromPower<BurnPower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var creature = Owner.Creature;

        ulong netId =
            RunManager.Instance.NetService.NetId;

        CenterCardCinematic.Start(netId);

        try
        {
            if (Owner.Character is Character.Kyo kyo &&
                play.Target != null)
            {
                Creature target = play.Target;

                // OPTIONAL DASH
                await kyo.KyoDashTo(
                    creature,
                    target,
                    durationSeconds: 0.2f,
                    distance: 200f,
                    forceMove: false,
                    forceLeftSide: true);

                // START ANIMATION TIMELINE
                var timer = Stopwatch.StartNew();

                kyo.PlayAnimation(
                    creature,
                    "kototsuki",
                    forceRestart: true);

                // BODY GA
                var relic = Owner.Relics
                    .OfType<KyoRelicBase>()
                    .FirstOrDefault();

                if (relic != null && relic.BodyGa == 1)
                {
                    AudioHelper.PlayRandomBodyGa2();
                    relic.BodyGa = 0;
                }

                // VOICE AND KOTOTSUKI VFX TIMELINE
                Task effects = PlayKototsukiEffects(
                    timer,
                    kyo,
                    target);

                int hitIndex = 0;

                // TWO-HIT ATTACK
                await CommonActions.CardAttack(
                        this,
                        play,
                        hitCount: DynamicVars["HitCount"].IntValue)
                    .WithNoAttackerAnim()
                    .WithWaitBeforeHit(0f, 0f)
                    .WithHitVfxNode(_ => null)
                    .BeforeDamage(async () =>
                    {
                        hitIndex++;

                        if (hitIndex == 1)
                        {
                            // FIRST HIT AT 200MS
                            await WaitUntil(timer, 200);

                            kyo.PlayVfxOnTarget(
                                target,
                                "res://Kyo/scenes/vfx.tscn",
                                "hit");

                            SfxCmd.Play(
                                "res://Kyo/sfx/punch_hit_1.ogg",
                                0.7f);
                        }
                        else
                        {
                            // SECOND HIT AT 550MS
                            await WaitUntil(timer, 550);

                            SfxCmd.Play(
                                "res://Kyo/sfx/fire_hit_big.ogg",
                                0.6f);

                            PlayFireVfx(target);
                        }
                    })
                    .Execute(choiceContext);

                await effects;

                // APPLY BURN
                if (target.IsAlive)
                {
                    await PowerCmd.Apply<BurnPower>(
                        choiceContext,
                        target,
                        DynamicVars["BurnPower"].BaseValue,
                        creature,
                        this);
                }

                // END AT 1100MS
                await WaitUntil(timer, 1100);
            }
            else
            {
                // FALLBACK
                await CommonActions.CardAttack(
                        this,
                        play,
                        hitCount: DynamicVars["HitCount"].IntValue)
                    .Execute(choiceContext);

                if (play.Target != null &&
                    play.Target.IsAlive)
                {
                    await PowerCmd.Apply<BurnPower>(
                        choiceContext,
                        play.Target,
                        DynamicVars["BurnPower"].BaseValue,
                        creature,
                        this);
                }
            }
        }
        finally
        {
            CenterCardCinematic.End(netId);
        }
    }

    private static async Task PlayKototsukiEffects(
        Stopwatch timer,
        Character.Kyo kyo,
        Creature target)
    {
        // 400MS: MOERO VOICE
        await WaitUntil(timer, 400);

        AudioHelper.PlayRandomMoero();

        // 500MS: KOTOTSUKI VFX
        await WaitUntil(timer, 500);

        kyo.PlayVfxOnTarget(
            target,
            "res://Kyo/scenes/vfx.tscn",
            "kototsuki");
    }

    private static void PlayFireVfx(Creature target)
    {
        var room = NCombatRoom.Instance;

        if (room == null)
            return;

        SfxCmd.Play(
            "event:/sfx/characters/attack_fire");

        var vfx = NGroundFireVfx.Create(target);

        if (vfx != null)
        {
            room.CombatVfxContainer.AddChildSafely(vfx);
        }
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
        DynamicVars["BurnPower"].UpgradeValueBy(2);
    }
}