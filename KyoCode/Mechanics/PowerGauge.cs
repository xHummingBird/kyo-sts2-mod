using System;
using BaseLib.Abstracts;
using BaseLib.BaseLibScenes;
using BaseLib.Patches.UI;
using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace Kyo.KyoCode.Mechanics;

public class PowerGauge() : BasicCustomResource("KYO_POWER_GAUGE")
{
    public const int Maximum = 10;

    public override int Amount
    {
        get => base.Amount;
        set => base.Amount = Math.Clamp(value, 0, Maximum);
    }

    private const float PowerGaugeYOffset = 30f;
    
    public override string IconPath =>
        "res://Kyo/images/charui/power_gauge_text.png";

    public override string TexturePath =>
        "res://Kyo/images/charui/power_gauge_ui.png";

    public override bool ApplySharedModification => false;
    
    public override bool ShouldShowDisplay() =>
        Owner?.Character is Kyo.KyoCode.Character.Kyo;
    
    public override void RegisterResourceVisuals<T>()
    {
        // =========================================================
        // COMBAT POWER GAUGE DISPLAY
        // =========================================================

        ExtraCombatUi.RegisterCombatUiElement(
            static (ui, player, combatState) =>
            {
                var playerCombatState =
                    player.PlayerCombatState;

                if (playerCombatState == null)
                    return null;

                if (CustomResources<T>.Get(playerCombatState)
                    is not BasicCustomResource resource)
                {
                    return null;
                }

                var tex =
                    PreloadManager.Cache.GetTexture2D(
                        resource.TexturePath);

                var display =
                    NAdditionalResourceDisplay.Create<T>(
                        player,
                        resource,
                        tex);

                ui.AddChild(display);
                
                display.PivotOffset = display.Size / 2f;
                display.Scale = new Vector2(1.3f, 1.3f);

                var energyPosition =
                    ui.EnergyCounterContainer.Position;

                display.Position = new Vector2(
                    energyPosition.X + 64f - display.Size.X / 2f,
                    energyPosition.Y - display.Size.Y + PowerGaugeYOffset
                );

                return display;
            },
            ExtraCombatUi.CombatUiPositioning.None
        );

        // =========================================================
        // CARD POWER GAUGE COST DISPLAY
        // =========================================================

        var getDisplay =
            ExtraCardUi.RegisterCreateCardUiElement(
                ExtraCardUi.CardUiPositioning.AroundCost,
                _ => new NAdditionalCostDisplay(
                    Id,
                    TexturePath,
                    MainColor),
                (card, model, display) =>
                {
                    if (model == null)
                        return false;

                    var cost =
                        CustomResources<T>.Cost(model);

                    if (cost == null)
                        return false;

                    display.UpdateCostVisual(
                        card,
                        cost,
                        PileType.None);

                    return true;
                });

        CustomResources<T>.UpdateCostVisuals +=
            (card, cost, pileType) =>
            {
                getDisplay(card).UpdateCostVisual(
                    card,
                    cost,
                    pileType);
            };
    }

}