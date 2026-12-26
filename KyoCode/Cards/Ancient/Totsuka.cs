using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Extensions;
using Godot;
using Kyo.KyoCode.Extensions;
using Kyo.KyoCode.Mechanics;
using Kyo.KyoCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;

namespace Kyo.KyoCode.Cards.Ancient;

public class Totsuka : KyoCard
{
    public Totsuka() : base(
        1,
        CardType.Attack,
        CardRarity.Ancient,
        TargetType.AllEnemies)
    {
        CustomResources<PowerGauge>.SetCanonicalCost(this, 6);
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(35m, ValueProp.Move)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<BurnPower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        ulong netId =
            RunManager.Instance.NetService.NetId;

        await TotsukaCinematic.Start(
            netId,
            Owner.Creature);

        try
        {
            if (Owner.Character is Character.Kyo kyo)
            {
                await PlayTotsukaAnimation(kyo);
            }

            // REAL DAMAGE AFTER THE CINEMATIC ANIMATION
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
        }
        finally
        {
            await TotsukaCinematic.End(netId);
        }
    }

    private async Task PlayTotsukaAnimation(
        Character.Kyo kyo)
    {
        var room = NCombatRoom.Instance;

        if (room == null)
            return;

        var kyoNode =
            room.GetCreatureNode(Owner.Creature);

        if (kyoNode == null)
            return;
        
        Vector2 destination = new Vector2(0, 200);

        float distance =
            kyoNode.Position.DistanceTo(destination);

        float duration =
            distance <= 100f ? 0.05f : 0.15f;

        var tween = kyoNode.CreateTween();

        tween.TweenProperty(
                kyoNode,
                "position",
                destination,
                duration)
            .SetTrans(Tween.TransitionType.Quad)
            .SetEase(Tween.EaseType.Out);

        await kyoNode.ToSignal(
            tween,
            Tween.SignalName.Finished);

        // START TIMELINE
        var timer = Stopwatch.StartNew();

        kyo.PlayAnimation(
            Owner.Creature,
            "totsuka",
            forceRestart: true);

        // 0MS: ENERGY CHARGE
        SfxCmd.Play(
            "res://Kyo/sfx/energy_charge.wav",
            0.7f);

        // 500MS: FIRE SFX
        await WaitUntil(timer, 500);

        SfxCmd.Play(
            "res://Kyo/sfx/fire_sfx.wav",
            1.1f);

        // 1300MS: TOTSUKA VFX ON LAST ENEMY
        await WaitUntil(timer, 1300);

        var enemies =
            CombatState.HittableEnemies.ToList();

        if (enemies.Count > 0)
        {
            kyo.PlayVfxOnTarget(
                enemies[^1],
                "res://Kyo/scenes/vfx.tscn",
                "totsuka");
        }

        // 1400MS: HIT VFX ON ALL ENEMIES
        await WaitUntil(timer, 1400);

        foreach (var enemy in CombatState.HittableEnemies)
        {
            kyo.PlayVfxOnTarget(
                enemy,
                "res://Kyo/scenes/vfx.tscn",
                "hit");
            
            var enemyNode =
                room.GetCreatureNode(enemy);

            enemyNode?.SetAnimationTrigger("hit");
        }

        SfxCmd.Play(
            "res://Kyo/sfx/totsuka.ogg",
            0.6f);

        AudioHelper.PlayVoice("totsuka.ogg");

        // 1600MS: FIRE CHARGE
        await WaitUntil(timer, 1600);

        SfxCmd.Play(
            "res://Kyo/sfx/fire_charge.wav",
            1.1f);

        // FINISH AT 2700MS
        await WaitUntil(timer, 2700);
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
        DynamicVars.Damage.UpgradeValueBy(5m);
    }
}