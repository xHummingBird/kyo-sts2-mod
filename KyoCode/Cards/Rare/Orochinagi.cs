using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Extensions;
using Kyo.KyoCode.Extensions;
using Kyo.KyoCode.Mechanics;
using Kyo.KyoCode.Powers;
using Kyo.KyoCode.Relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;

namespace Kyo.KyoCode.Cards.Rare;

public class Orochinagi : KyoCard, IFinisher
{
    public Orochinagi() : base(
        1,
        CardType.Attack,
        CardRarity.Rare,
        TargetType.AllEnemies)
    {
        CustomResources<PowerGauge>.SetCanonicalCost(this, 5);
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(25m, ValueProp.Move)
    ];
    
    protected override bool ShouldGlowGoldInternal =>
        KyoEnhancementManager.IsEnhanced(this);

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
            var enemies = CombatState.HittableEnemies.ToList();

            if (Owner.Character is Character.Kyo kyo &&
                enemies.Count > 0)
            {
                var firstEnemy = enemies[0];

                // OPTIONAL DASH TO FIRST ENEMY
                await kyo.KyoDashTo(
                    creature,
                    firstEnemy,
                    durationSeconds: 0.2f,
                    distance: 200f,
                    forceMove: false,
                    forceLeftSide: true);

                // START ANIMATION TIMELINE
                var timer = Stopwatch.StartNew();

                kyo.PlayAnimation(
                    creature,
                    "orochinagi",
                    forceRestart: true);

                // 0MS: CHARGING SOUNDS
                SfxCmd.Play(
                    "res://Kyo/sfx/energy_charge.wav",
                    0.7f);

                SfxCmd.Play(
                    "res://Kyo/sfx/fire_charge.wav");

                // 600MS: OROCHINAGI VOICE
                await WaitUntil(timer, 600);

                AudioHelper.PlayVoice("orochinagi.ogg");

                // 700MS: OROCHINAGI VFX
                await WaitUntil(timer, 700);

                kyo.PlayVfxOnTarget(
                    firstEnemy,
                    "res://Kyo/scenes/vfx.tscn",
                    "orochinagi");

                // 750MS: BIG FIRE HIT SOUND
                await WaitUntil(timer, 750);

                SfxCmd.Play(
                    "res://Kyo/sfx/fire_hit_big.ogg",
                    0.6f);

                // 800MS: DAMAGE TO ALL ENEMIES
                await WaitUntil(timer, 800);

                await DamageCmd.Attack(
                        DynamicVars.Damage.BaseValue)
                    .WithValueProp(ValueProp.Move)
                    .FromCard(this, play)
                    .TargetingAllOpponents(CombatState)
                    .WithNoAttackerAnim()
                    .WithWaitBeforeHit(0f, 0f)
                    .BeforeDamage(async () =>
                    {
                        PlayFireVfx();
                        await Task.CompletedTask;
                    })
                    .Execute(choiceContext);

                // TRIGGER BURN ON ALL SURVIVING ENEMIES
                await TriggerBurnOnAllEnemies();

                // FINISH AT 1200MS
                await WaitUntil(timer, 1200);
            }
            else
            {
                // FALLBACK
                await DamageCmd.Attack(
                        DynamicVars.Damage.BaseValue)
                    .WithValueProp(ValueProp.Move)
                    .FromCard(this, play)
                    .TargetingAllOpponents(CombatState)
                    .Execute(choiceContext);

                await TriggerBurnOnAllEnemies();
            }
        }
        finally
        {
            CenterCardCinematic.End(netId);
        }
    }

    private void PlayFireVfx()
    {
        var room = NCombatRoom.Instance;

        if (room == null)
            return;

        SfxCmd.Play(
            "event:/sfx/characters/attack_fire");

        foreach (var target in CombatState.HittableEnemies)
        {
            var vfx = NGroundFireVfx.Create(target);

            if (vfx != null)
            {
                room.CombatVfxContainer.AddChildSafely(vfx);
            }
        }
    }

    private async Task TriggerBurnOnAllEnemies()
    {
        var enemies = CombatState.HittableEnemies.ToList();

        foreach (var enemy in enemies)
        {
            if (!enemy.IsAlive)
                continue;

            var burn = enemy.GetPower<BurnPower>();

            if (burn != null && burn.Amount > 0)
            {
                await burn.Trigger();
            }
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
        DynamicVars.Damage.UpgradeValueBy(7m);
    }
}