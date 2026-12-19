using System;
using System.Linq;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.HoverTips;
using Kyo.KyoCode.Extensions;
using Kyo.KyoCode.Relics;

namespace Kyo.KyoCode.Mechanics;

public partial class ComboDisplay : Control
{
    public static ComboDisplay? Instance { get; private set; }

    private Control? _comboDisplay;
    private RichTextLabel? _comboLabel;
    private Player? _player;

    private IHoverTip? _comboHoverTip;

    private int _lastCombo = -1;

    private Tween? _comboPopTween;

    private bool _exiting;

    private static readonly Color ComboGainColor =
        new Color(1f, 0.75f, 0.25f);

    public override void _Ready()
    {
        Instance = this;

        Name = "ComboDisplayOverlay";

        MouseFilter = MouseFilterEnum.Stop;

        CallDeferred(nameof(Setup));
    }

    private async void Setup()
    {
        if (!IsInsideTree())
            return;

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

        var scene = GD.Load<PackedScene>(
            "res://Kyo/scenes/combo_display.tscn");

        if (scene == null)
        {
            GD.PushError(
                "[Kyo Combo] Failed to load combo_display.tscn");

            QueueFree();
            return;
        }

        _comboDisplay = scene.Instantiate<Control>();

        AddChild(_comboDisplay);

        _comboDisplay.MouseFilter =
            MouseFilterEnum.Stop;

        // Give the overlay a proper size.
        SetAnchorsPreset(LayoutPreset.TopLeft);

        Position = Vector2.Zero;
        Size = new Vector2(120f, 40f);

        _comboDisplay.SetAnchorsPreset(LayoutPreset.TopLeft);

        _comboDisplay.Position =
            new Vector2(2f, -125f);

        _comboDisplay.Size =
            new Vector2(120f, 40f);

        _comboDisplay.Visible = true;

        _comboLabel =
            _comboDisplay.GetNodeOrNull<RichTextLabel>(
                "%ComboLabel");

        if (_comboLabel == null)
        {
            GD.PushError(
                "[Kyo Combo] Could not find %ComboLabel");

            QueueFree();
            return;
        }

        // =========================================================
        // FONT
        // =========================================================

        var font = GD.Load<FontFile>(
            "res://Kyo/font/HVCocktailRegular.ttf");

        if (font != null)
        {
            var variation = new FontVariation
            {
                BaseFont = font,
                SpacingGlyph = 10
            };

            _comboLabel.AddThemeFontOverride(
                "normal_font",
                variation);
        }

        _comboLabel.BbcodeEnabled = true;

        _comboLabel.AddThemeFontSizeOverride(
            "normal_font_size",
            72);

        _comboLabel.AddThemeColorOverride(
            "default_color",
            Colors.White);

        _comboLabel.AddThemeColorOverride(
            "font_outline_color",
            new Color("#54230F"));

        _comboLabel.AddThemeConstantOverride(
            "outline_size",
            4);
        _comboLabel.AddThemeConstantOverride(
            "normal_font_char_spacing",
            5);

        // Gradient shader is already assigned in combo_display.tscn.

        // =========================================================
        // HOVER TIP
        // =========================================================

        _comboHoverTip =
            KyoStaticHoverTips.ComboHits;

        _comboLabel.MouseFilter =
            MouseFilterEnum.Stop;

        _comboLabel.MouseEntered +=
            OnComboHovered;

        _comboLabel.MouseExited +=
            OnUnhovered;

        RefreshDisplay();
    }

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
        UpdateComboDisplay(
            GetCurrentCombo());
    }

    private void UpdateComboDisplay(int value)
    {
        var label = _comboLabel;

        if (label == null)
            return;

        if (!GodotObject.IsInstanceValid(label))
            return;

        if (label.IsQueuedForDeletion())
            return;

        try
        {
            label.Text =
                $"[center]{value:D2}[/center]";
        }
        catch (ObjectDisposedException)
        {
            return;
        }

        if (value == _lastCombo)
            return;

        int displayCombo = Math.Min(value, 99);
        label.Text = $"[center]{displayCombo:D2}[/center]";

        if (_lastCombo >= 0 && value > _lastCombo)
        {
            PlayPop();
        }

        _lastCombo = value;
    }

    private void PlayPop()
    {
        var label = _comboLabel;

        if (label == null)
            return;

        if (_comboPopTween != null &&
            GodotObject.IsInstanceValid(_comboPopTween))
        {
            _comboPopTween.Kill();
        }

        label.Scale = Vector2.One;
        label.Modulate = ComboGainColor;

        _comboPopTween = label.CreateTween();

        _comboPopTween.TweenProperty(
                label,
                "scale",
                new Vector2(1.25f, 1.25f),
                0.10f)
            .SetTrans(Tween.TransitionType.Quad)
            .SetEase(Tween.EaseType.Out);

        _comboPopTween.TweenProperty(
                label,
                "scale",
                Vector2.One,
                0.35f)
            .SetTrans(Tween.TransitionType.Quad)
            .SetEase(Tween.EaseType.Out);

        _comboPopTween.Parallel()
            .TweenProperty(
                label,
                "modulate",
                Colors.White,
                0.35f);
    }

    private void OnComboHovered()
    {
        if (_comboHoverTip == null)
            return;

        NHoverTipSet.Clear();

        var tip = NHoverTipSet.CreateAndShow(
            this,
            _comboHoverTip);

        tip.GlobalPosition =
            GlobalPosition +
            new Vector2(-75f, -450f);

        tip.MouseFilter =
            MouseFilterEnum.Ignore;
    }

    private void OnUnhovered()
    {
        NHoverTipSet.Remove(this);
    }

    public override void _ExitTree()
    {
        _exiting = true;

        if (_comboPopTween != null &&
            GodotObject.IsInstanceValid(_comboPopTween))
        {
            _comboPopTween.Kill();
        }

        NHoverTipSet.Remove(this);

        _comboLabel = null;
        _comboDisplay = null;
        _player = null;
        _comboHoverTip = null;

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
public static class KyoComboDisplayPatch
{
    [HarmonyPostfix]
    public static void Postfix(NEnergyCounter __instance)
    {
        if (__instance == null)
            return;

        if (!GodotObject.IsInstanceValid(__instance))
            return;

        if (__instance.IsQueuedForDeletion())
            return;

        if (__instance.GetNodeOrNull<ComboDisplay>(
                "ComboDisplayOverlay") != null)
        {
            return;
        }

        __instance.AddChild(
            new ComboDisplay
            {
                Name = "ComboDisplayOverlay"
            });
    }
}