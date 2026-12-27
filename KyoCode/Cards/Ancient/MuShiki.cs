using System.Diagnostics;
using BaseLib.Abstracts;
using BaseLib.Utils;
using Kyo.KyoCode.Extensions;
using Kyo.KyoCode.Mechanics;
using Kyo.KyoCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Kyo.KyoCode.Cards.Ancient;

public class MuShiki : KyoCard, IFinisher
{
    public MuShiki() : base(
        0,
        CardType.Attack,
        CardRarity.Ancient,
        TargetType.AnyEnemy)
    {
        CustomResources<PowerGauge>.SetCanonicalCost(this, 3);
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(10m, ValueProp.Move),
        new HitCountVar(2),
        new PowerVar<BurnPower>(8)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        KyoStaticHoverTips.ComboFinisher,
        HoverTipFactory.FromPower<BurnPower>()
    ];
    
    protected override bool ShouldGlowGoldInternal =>
        KyoEnhancementManager.IsEnhanced(this);

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var creature = Owner.Creature;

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

            var timer = Stopwatch.StartNew();

            // MUSHIKI ANIMATION
            kyo.PlayAnimation(
                creature,
                "mushiki",
                forceRestart: true);

            // 0MS: VOICE
            AudioHelper.PlayVoice("mushiki.ogg");

            // 150MS: ENERGY CHARGE
            await WaitUntil(timer, 150);

            SfxCmd.Play(
                "res://Kyo/sfx/energy_charge.wav",
                0.7f);

            int hitIndex = 0;
            Creature? currentTarget = null;

            // TWO-HIT ATTACK
            await CommonActions.CardAttack(
                    this,
                    play,
                    hitCount: DynamicVars["HitCount"].IntValue)
                .WithNoAttackerAnim()
                .WithWaitBeforeHit(0f, 0f)
                .WithHitVfxNode(hitTarget =>
                {
                    currentTarget = hitTarget;
                    return null;
                })
                .BeforeDamage(async () =>
                {
                    hitIndex++;

                    if (hitIndex == 1)
                    {
                        // FIRST HIT AT 717MS
                        await WaitUntil(timer, 717);

                        SfxCmd.Play(
                            "res://Kyo/sfx/fire_hit_big_2.ogg",
                            0.6f);

                        if (currentTarget != null)
                        {
                            kyo.PlayVfxOnTarget(
                                currentTarget,
                                "res://Kyo/scenes/vfx.tscn",
                                "hit");
                        }
                    }
                    else
                    {
                        // SECOND HIT AT 1083MS
                        await WaitUntil(timer, 1083);

                        SfxCmd.Play(
                            "res://Kyo/sfx/fire_hit_big.ogg",
                            0.6f);

                        if (currentTarget != null)
                        {
                            kyo.PlayVfxOnTarget(
                                currentTarget,
                                "res://Kyo/scenes/vfx.tscn",
                                "bodega_a");
                        }
                    }
                })
                .Execute(choiceContext);
        }
        else
        {
            // FALLBACK
            await CommonActions.CardAttack(
                    this,
                    play,
                    hitCount: DynamicVars["HitCount"].IntValue)
                .Execute(choiceContext);
        }

        // APPLY BURN TO ALL SURVIVING ENEMIES
        var enemies = CombatState.HittableEnemies.ToList();

        foreach (var enemy in enemies)
        {
            if (!enemy.IsAlive)
                continue;

            await PowerCmd.Apply<BurnPower>(
                choiceContext,
                enemy,
                DynamicVars["BurnPower"].BaseValue,
                creature,
                this);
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
        DynamicVars.Damage.UpgradeValueBy(2m);
        DynamicVars["BurnPower"].UpgradeValueBy(2);
    }
}