using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using Kyo.KyoCode.Extensions;
using Godot;
using HarmonyLib;
using Kyo.KyoCode.Cards.Basic;
using Kyo.KyoCode.Cards.Uncommon;
using Kyo.KyoCode.Relics;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;

namespace Kyo.KyoCode.Character;

public class Kyo : PlaceholderCharacterModel
{
    public const string CharacterId = "Kyo";

    public static readonly Color Color = new("ffffff");

    private Vector2? _combatHomePosition;
    private bool _isReturningHome;

    private const float PositionTolerance = 2f;

    public override Color NameColor => Color;
    public override CharacterGender Gender => CharacterGender.Masculine;
    public override int StartingHp => 75;

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<StrikeKyo>(),
        ModelDb.Card<StrikeKyo>(),
        ModelDb.Card<StrikeKyo>(),
        ModelDb.Card<MigiriUdachi>(),
        ModelDb.Card<HeavyPunch>(),
        ModelDb.Card<LightPunch>(),
        ModelDb.Card<DefendKyo>(),
        ModelDb.Card<DefendKyo>(),
        ModelDb.Card<DefendKyo>(),
        ModelDb.Card<DefendKyo>(),
        ModelDb.Card<DefendKyo>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<KyosGloves>()
    ];

    public override CardPoolModel CardPool =>
        ModelDb.CardPool<KyoCardPool>();

    public override RelicPoolModel RelicPool =>
        ModelDb.RelicPool<KyoRelicPool>();

    public override PotionPoolModel PotionPool =>
        ModelDb.PotionPool<KyoPotionPool>();

    public override Control CustomIcon
    {
        get
        {
            var icon =
                NodeFactory<Control>.CreateFromResource(
                    CustomIconTexturePath);

            icon.SetAnchorsAndOffsetsPreset(
                Control.LayoutPreset.FullRect);

            return icon;
        }
    }

    public override CustomEnergyCounter? CustomEnergyCounter =>
        new(
            EnergyCounterPaths,
            new Color(0.2f, 0.2f, 0.2f),
            new Color(1f, 1f, 1f));

    private string EnergyCounterPaths(int i)
    {
        return i switch
        {
            1 => "charui/big_energy.png".ImagePath(),
            _ => "charui/blank.png".ImagePath()
        };
    }

    public override string CustomIconTexturePath =>
        "character_icon_kyo.png".CharacterUiPath();

    public override string CustomCharacterSelectIconPath =>
        "char_select_kyo.png".CharacterUiPath();

    public override string CustomCharacterSelectLockedIconPath =>
        "char_select_kyo_locked.png".CharacterUiPath();

    public override string CustomMapMarkerPath =>
        "map_marker_kyo.png".CharacterUiPath();
    
    public override string CustomRestSiteAnimPath =>
        "res://Kyo/scenes/kyo_rest_site.tscn";

    public override string CustomCharacterSelectBg =>
        "res://Kyo/images/charui/char_selection_bg_kyo.tscn";

    public override string CustomMerchantAnimPath =>
        "res://Kyo/scenes/kyo_merchant.tscn";

    public override string CharacterSelectSfx =>
        "res://Kyo/sounds/victory_3.ogg";
    
    public override string? CustomArmPointingTexturePath => "hand_kyo_point.png".CharacterUiPath();
    public override string? CustomArmRockTexturePath => "hand_kyo_rock.png".CharacterUiPath();
    public override string? CustomArmPaperTexturePath => "hand_kyo_paper.png".CharacterUiPath();
    public override string? CustomArmScissorsTexturePath => "hand_kyo_scissor.png".CharacterUiPath();


    // =========================================================
    // ANIMATION
    // =========================================================
    
    private const string CustomVisualScenePath =
        "res://Kyo/scenes/kyo.tscn";

    public override NCreatureVisuals? CreateCustomVisuals()
    {
        KyoAssets.EnsurePreloaded();
        return NodeFactory<NCreatureVisuals>.CreateFromScene(
            CustomVisualScenePath);
    }

    public (float total, float[] impacts) PlayAnimation(
        Creature creature,
        string trigger,
        bool? forceRestart = null)
    {
        if (creature == null || string.IsNullOrEmpty(trigger))
            return (0f, Array.Empty<float>());

        var node =
            NCombatRoom.Instance?.GetCreatureNode(creature);

        if (node?.Visuals == null)
            return (0f, Array.Empty<float>());

        var animPlayer =
            node.Visuals.GetNodeOrNull<AnimationPlayer>(
                "AnimationPlayer");

        if (animPlayer == null)
            return (0f, Array.Empty<float>());

        string godotTrigger = trigger.ToLowerInvariant() switch
        {
            "hit" => "hurt",
            "idle" => "idle",
            "dead" => "die",
            "die" => "die",
            _ => trigger
        };

        if (!animPlayer.HasAnimation(godotTrigger))
            return (0f, Array.Empty<float>());

        var anim =
            animPlayer.GetAnimation(godotTrigger);

        float totalLength =
            (float)anim.Length;

        if (forceRestart == true &&
            animPlayer.CurrentAnimation == godotTrigger)
        {
            animPlayer.Stop();
        }

        animPlayer.Play(godotTrigger);

        if (godotTrigger != "idle" &&
            godotTrigger != "die")
        {
            animPlayer.Queue("idle");
        }

        return (totalLength, Array.Empty<float>());
    }


    // =========================================================
    // DISTANCE CHECKS
    // =========================================================

    public float DistanceToTarget(
        Creature player,
        Creature target)
    {
        var node =
            NCombatRoom.Instance?.GetCreatureNode(player);

        var targetNode =
            NCombatRoom.Instance?.GetCreatureNode(target);

        if (node == null || targetNode == null)
            return float.MaxValue;

        return Mathf.Abs(
            node.GlobalPosition.X -
            targetNode.GlobalPosition.X);
    }
    
    public Node2D? PlayVfxOnTarget(
        Creature target,
        string path,
        string animName)
    {
        var targetNode =
            NCombatRoom.Instance?.GetCreatureNode(target);

        if (targetNode?.Visuals == null)
            return null;

        var scene = GD.Load<PackedScene>(path);

        if (scene == null)
            return null;

        var vfx = scene.Instantiate<Node2D>();

        targetNode.Visuals.AddChild(vfx);
        vfx.Position = Vector2.Zero;

        var animPlayer =
            vfx.GetNodeOrNull<AnimationPlayer>(
                "AnimationPlayer");

        if (animPlayer != null &&
            animPlayer.HasAnimation(animName))
        {
            animPlayer.Play(animName);
        }

        return vfx;
    }

    public bool IsEnemyNearby(
        Creature player,
        float distance = 250f)
    {
        var playerNode =
            NCombatRoom.Instance?.GetCreatureNode(player);

        if (playerNode == null)
            return false;

        var combatState =
            MegaCrit.Sts2.Core.Combat.CombatManager
                .Instance?.DebugOnlyGetState();

        if (combatState == null)
            return false;

        return combatState.HittableEnemies.Any(enemy =>
        {
            var enemyNode =
                NCombatRoom.Instance?.GetCreatureNode(enemy);

            return enemyNode != null &&
                   Mathf.Abs(
                       playerNode.GlobalPosition.X -
                       enemyNode.GlobalPosition.X)
                   <= distance;
        });
    }


    // =========================================================
    // COMBAT HOME POSITION
    // =========================================================

    public void RememberCombatHomePosition(
        Creature creature,
        bool overwrite = false)
    {
        var node =
            NCombatRoom.Instance?.GetCreatureNode(creature);

        if (node == null)
            return;

        if (!_combatHomePosition.HasValue || overwrite)
        {
            _combatHomePosition = node.Position;
        }
    }

    public void ForgetCombatHomePosition()
    {
        _combatHomePosition = null;
        _isReturningHome = false;
    }

    public bool IsAtCombatHomePosition(
        Creature creature)
    {
        if (!_combatHomePosition.HasValue)
            return true;

        var node =
            NCombatRoom.Instance?.GetCreatureNode(creature);

        if (node == null)
            return true;

        return node.Position.DistanceTo(
                   _combatHomePosition.Value)
               <= PositionTolerance;
    }

    public bool IsCommitted(Creature creature)
    {
        return !IsAtCombatHomePosition(creature);
    }


    // =========================================================
    // DASH TO TARGET
    // =========================================================

    public async Task<bool> KyoDashTo(
        Creature player,
        Creature target,
        float durationSeconds = 0.2f,
        float distance = 200f,
        bool forceMove = false,
        bool forceLeftSide = true,
        string? overrideAnim = null)
    {
        var node =
            NCombatRoom.Instance?.GetCreatureNode(player);

        var targetNode =
            NCombatRoom.Instance?.GetCreatureNode(target);

        if (node == null || targetNode == null)
            return false;

        float currentDistance =
            Mathf.Abs(
                node.GlobalPosition.X -
                targetNode.GlobalPosition.X);

        bool playerIsLeftOfTarget =
            node.GlobalPosition.X <
            targetNode.GlobalPosition.X;

        bool needsSideCorrection =
            forceLeftSide &&
            !playerIsLeftOfTarget;

        bool isWithinRange =
            currentDistance <= distance;

        // SKIP DASH IF ALREADY IN RANGE
        if (!forceMove &&
            isWithinRange &&
            !needsSideCorrection)
        {
            return false;
        }

        Vector2 offsetDir;

        if (forceLeftSide)
        {
            offsetDir = Vector2.Left;
        }
        else
        {
            offsetDir =
                playerIsLeftOfTarget
                    ? Vector2.Left
                    : Vector2.Right;
        }

        Vector2 targetPos =
            targetNode.GlobalPosition +
            offsetDir * distance;

        // SHORT-DISTANCE DASH: 100MS WITHIN 300 PIXELS
        float actualDuration =
            currentDistance < 300f
                ? 0.1f
                : durationSeconds;

        PlayAnimation(
            player,
            overrideAnim ?? "dash");

        var tween = node.CreateTween();

        tween.TweenProperty(
                node,
                "global_position",
                targetPos,
                actualDuration)
            .SetTrans(Tween.TransitionType.Quad)
            .SetEase(Tween.EaseType.Out);

        await node.ToSignal(
            tween,
            Tween.SignalName.Finished);

        return true;
    }


    // =========================================================
    // RETURN TO COMBAT HOME
    // =========================================================

    public async Task ReturnToCombatHome(
        Creature player,
        string? animation = "retreat",
        bool goIdle = true,
        float durationSeconds = 0.3f)
    {
        if (_isReturningHome)
            return;

        var node =
            NCombatRoom.Instance?.GetCreatureNode(player);

        if (node == null || !_combatHomePosition.HasValue)
            return;

        if (node.Position.DistanceTo(
                _combatHomePosition.Value)
            <= PositionTolerance)
        {
            node.Position = _combatHomePosition.Value;

            if (goIdle)
                PlayAnimation(player, "idle");

            return;
        }

        _isReturningHome = true;

        try
        {
            if (!string.IsNullOrEmpty(animation))
            {
                PlayAnimation(player, animation);
            }

            var tween = node.CreateTween();

            tween.TweenProperty(
                    node,
                    "position",
                    _combatHomePosition.Value,
                    durationSeconds)
                .SetTrans(Tween.TransitionType.Quad)
                .SetEase(Tween.EaseType.InOut);

            await node.ToSignal(
                tween,
                Tween.SignalName.Finished);

            node.Position = _combatHomePosition.Value;

            if (goIdle)
            {
                PlayAnimation(player, "idle");
            }
        }
        finally
        {
            _isReturningHome = false;
        }
    }
}

// =========================================================
// AUTOMATIC ANIMATION TRIGGERS
// =========================================================

[HarmonyPatch(
    typeof(NCreature),
    nameof(NCreature.SetAnimationTrigger))]
public static class KyoSetAnimationTriggerPatch
{
    [HarmonyPrefix]
    public static bool Prefix(
        NCreature __instance,
        string trigger)
    {
        if (__instance.Entity?.Player?.Character is Kyo character)
        {
            character.PlayAnimation(
                __instance.Entity,
                trigger);

            return false;
        }

        return true;
    }
}


// =========================================================
// DEATH ANIMATION
// =========================================================

[HarmonyPatch(
    typeof(NCreature),
    nameof(NCreature.StartDeathAnim))]
public static class KyoDeathAnimationPatch
{
    [HarmonyPostfix]
    public static void Postfix(
        NCreature __instance,
        ref float __result)
    {
        if (__instance.Entity?.Player?.Character is not Kyo character)
            return;

        AudioHelper.PlayRandomGameover();

        character.PlayAnimation(
            __instance.Entity,
            "die");

        var animPlayer =
            __instance.Visuals.GetNodeOrNull<AnimationPlayer>(
                "AnimationPlayer");

        __result =
            animPlayer?.GetAnimation("die")?.Length
            ?? 1.5f;
    }
}


// =========================================================
// VICTORY ANIMATION
// =========================================================

[HarmonyPatch(
    typeof(Hook),
    nameof(Hook.AfterCombatVictory))]
public static class KyoVictoryAnimationPatch
{
    [HarmonyPostfix]
    public static void Postfix(
        IRunState runState,
        CombatState? combatState)
    {
        var creatures =
            combatState?.Creatures?
                .Where(c => c.IsPlayer);

        if (creatures == null)
            return;

        foreach (var creature in creatures)
        {
            if (creature.Player?.Character is not Kyo)
                continue;

            var node =
                NCombatRoom.Instance?
                    .GetCreatureNode(creature);

            var animPlayer =
                node?.Visuals?
                    .GetNodeOrNull<AnimationPlayer>(
                        "AnimationPlayer");

            if (animPlayer == null)
                continue;

            AudioHelper.PlayRandomVictory();

            animPlayer.Play("victory");
        }
    }
}


// =========================================================
// HIT AND BLOCK ANIMATIONS
// =========================================================

[HarmonyPatch(
    typeof(Hook),
    nameof(Hook.AfterDamageReceived))]
public static class KyoDamageAnimationPatch
{
    [HarmonyPostfix]
    public static void Postfix(
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer)
    {
        if (target.Player?.Character is not Kyo character)
            return;

        if (dealer == null ||
            dealer.Side != CombatSide.Enemy)
            return;

        if (props.HasFlag(ValueProp.SkipHurtAnim) ||
            props.HasFlag(ValueProp.Unpowered))
            return;

        if (result.WasFullyBlocked &&
            result.BlockedDamage > 0)
        {
            character.PlayAnimation(
                target,
                "block");
        }
        else if (result.UnblockedDamage > 0 &&
                 !target.IsDead)
        {
            character.PlayAnimation(
                target,
                "hit");

            if (target.CurrentHp < 20)
            {
                AudioHelper.PlayRandomDamagedCritical();
            }
            else if (result.UnblockedDamage < 10)
            {
                AudioHelper.PlayRandomDamaged();
            }
            else
            {
                AudioHelper.PlayRandomDamagedHigh();
            }
        }
    }
}