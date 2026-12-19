using System;
using System.Linq;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Combat;
using Kyo.KyoCode.Relics;

namespace Kyo.KyoCode.Mechanics;

public partial class HitDisplay : Control
{
    public static HitDisplay? Instance { get; private set; }

    private Control? _hitDisplay;
    private Player? _player;

    private readonly Sprite2D?[] _bars = new Sprite2D?[10];
    private readonly Tween?[] _barTweens = new Tween?[10];
    private readonly Vector2[] _barOriginalScales = new Vector2[10];

    private int _lastCombo = -1;
    private bool _exiting;

    private const float BarPopScale = 1.5f;
    private const float BarPopDuration = 0.2f;

    // Adjust this to reposition the entire HitDisplay.
    private static readonly Vector2 DisplayPosition =
        new Vector2(-25f, -90f);

    // =============================================================
    // INITIALIZATION
    // =============================================================

    public override void _Ready()
    {
        Instance = this;

        Name = "HitDisplayOverlay";

        MouseFilter = MouseFilterEnum.Ignore;

        CallDeferred(nameof(Setup));
    }

    private async void Setup()
    {
        if (!IsInsideTree())
            return;

        // Wait for the local player.
        for (int i = 0; i < 60; i++)
        {
            if (_exiting || !IsInsideTree())
                return;

            var state =
                CombatManager.Instance?.DebugOnlyGetState();

            var player = state?.Players
                .FirstOrDefault(p => LocalContext.IsMe(p));

            if (player != null)
            {
                if (player.Character is not Character.Kyo)
                {
                    QueueFree();
                    return;
                }

                _player = player;
                break;
            }

            var tree = GetTree();

            if (tree == null)
                return;

            await ToSignal(
                tree,
                SceneTree.SignalName.ProcessFrame);
        }

        if (_player == null)
        {
            QueueFree();
            return;
        }

        if (_exiting || !IsInsideTree())
            return;

        // =========================================================
        // LOAD SCENE
        // =========================================================

        var scene = GD.Load<PackedScene>(
            "res://Kyo/scenes/hit_display.tscn");

        if (scene == null)
        {
            GD.PushError(
                "[Kyo HitDisplay] Failed to load hit_display.tscn");

            QueueFree();
            return;
        }

        _hitDisplay = scene.Instantiate<Control>();

        AddChild(_hitDisplay);

        _hitDisplay.MouseFilter =
            MouseFilterEnum.Stop;
        
        var background =
            _hitDisplay.GetNodeOrNull<TextureRect>("Background");

        if (background != null)
        {
            background.MouseFilter =
                MouseFilterEnum.Stop;
        }

        // =========================================================
        // POSITION
        // =========================================================

        SetAnchorsPreset(LayoutPreset.TopLeft);

        Position = Vector2.Zero;

        _hitDisplay.SetAnchorsPreset(
            LayoutPreset.TopLeft);

        _hitDisplay.Position = DisplayPosition;

        _hitDisplay.Visible = true;

        // Keep the scene's original 150px width.
        // Do not override _hitDisplay.Size.

        // =========================================================
        // GET BAR NODES
        // =========================================================

        for (int i = 0; i < 10; i++)
        {
            string barName = $"bar{i + 1}";

            var bar =
                _hitDisplay.GetNodeOrNull<Sprite2D>(barName);

            _bars[i] = bar;

            if (bar == null)
            {
                GD.PushWarning(
                    $"[Kyo HitDisplay] Missing node: {barName}");

                continue;
            }

            _barOriginalScales[i] = bar.Scale;

            // Start with all segments hidden.
            bar.Visible = false;
        }

        // =========================================================
        // INITIAL DISPLAY
        // =========================================================

        RefreshDisplay();
    }

    // =============================================================
    // UPDATE
    // =============================================================

    public override void _Process(double delta)
    {
        if (_exiting)
            return;

        if (_player == null)
            return;

        if (!CombatManager.Instance.IsInProgress)
            return;

        RefreshDisplay();
    }

    private KyoRelicBase? GetKyoRelic()
    {
        return _player?.Relics
            .OfType<KyoRelicBase>()
            .FirstOrDefault();
    }

    private int GetCurrentCombo()
    {
        return GetKyoRelic()?.StoredCombo ?? 0;
    }

    private void RefreshDisplay()
    {
        int combo = GetCurrentCombo();

        if (combo == _lastCombo)
            return;

        UpdateBars(combo);

        _lastCombo = combo;
    }

    // =============================================================
    // COMBO PROGRESS
    // =============================================================

    private static int GetFilledSegments(int combo)
    {
        if (combo <= 0)
            return 0;

        return ((combo - 1) % 10) + 1;
    }

    private void UpdateBars(int combo)
    {
        int filledSegments = GetFilledSegments(combo);

        bool animate =
            _lastCombo >= 0 &&
            combo > _lastCombo;

        int previousFilled =
            GetFilledSegments(_lastCombo);

        bool newCycle =
            animate &&
            filledSegments < previousFilled;

        for (int i = 0; i < _bars.Length; i++)
        {
            var bar = _bars[i];

            if (bar == null ||
                !GodotObject.IsInstanceValid(bar))
                continue;

            bool wasVisible = bar.Visible;
            bool shouldBeVisible = i < filledSegments;

            bar.Visible = shouldBeVisible;

            if (!shouldBeVisible)
            {
                if (_barTweens[i] != null &&
                    GodotObject.IsInstanceValid(_barTweens[i]))
                {
                    _barTweens[i]!.Kill();
                    _barTweens[i] = null;
                }

                bar.Scale = _barOriginalScales[i];
                continue;
            }

            if (animate &&
                (!wasVisible || (newCycle && i == 0)))
            {
                PlayBarPop(i);
            }
        }
    }

    // =============================================================
    // BAR POP ANIMATION
    // =============================================================

    private void PlayBarPop(int index)
    {
        var bar = _bars[index];

        if (bar == null ||
            !GodotObject.IsInstanceValid(bar))
            return;

        if (_barTweens[index] != null &&
            GodotObject.IsInstanceValid(_barTweens[index]))
        {
            _barTweens[index]!.Kill();
        }

        Vector2 originalScale =
            _barOriginalScales[index];

        // Start enlarged.
        bar.Scale = originalScale * BarPopScale;

        var tween = bar.CreateTween();

        // Shrink back to normal size.
        tween.TweenProperty(
                bar,
                "scale",
                originalScale,
                BarPopDuration)
            .SetTrans(Tween.TransitionType.Back)
            .SetEase(Tween.EaseType.Out);

        _barTweens[index] = tween;
    }

    // =============================================================
    // CLEANUP
    // =============================================================

    public override void _ExitTree()
    {
        _exiting = true;

        for (int i = 0; i < _barTweens.Length; i++)
        {
            if (_barTweens[i] != null &&
                GodotObject.IsInstanceValid(_barTweens[i]))
            {
                _barTweens[i]!.Kill();
            }

            _barTweens[i] = null;
            _bars[i] = null;
        }

        _hitDisplay = null;
        _player = null;

        if (Instance == this)
            Instance = null;
    }
}

// =============================================================
// AUTOMATIC COMBAT UI ATTACHMENT
// =============================================================

[HarmonyPatch(
    typeof(NEnergyCounter),
    nameof(NEnergyCounter._Ready))]
public static class KyoHitDisplayPatch
{
    [HarmonyPostfix]
    public static void Postfix(
        NEnergyCounter __instance)
    {
        if (__instance == null)
            return;

        if (!GodotObject.IsInstanceValid(__instance))
            return;

        if (__instance.IsQueuedForDeletion())
            return;

        if (__instance.GetNodeOrNull<HitDisplay>(
                "HitDisplayOverlay") != null)
        {
            return;
        }

        __instance.AddChild(
            new HitDisplay
            {
                Name = "HitDisplayOverlay"
            });
    }
}