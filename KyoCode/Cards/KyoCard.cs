using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Kyo.KyoCode.Character;
using Kyo.KyoCode.Extensions;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization;

namespace Kyo.KyoCode.Cards;

[Pool(typeof(KyoCardPool))]
public abstract class KyoCard(int cost, CardType type, CardRarity rarity, TargetType target) :
    CustomCardModel(cost, type, rarity, target)
{
    public override string CustomPortraitPath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigCardImagePath();

    public override string PortraitPath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigCardImagePath();

    public override string BetaPortraitPath =>
        $"beta/{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigCardImagePath();

    protected override void AddExtraArgsToDescription(
        LocString description)
    {
        base.AddExtraArgsToDescription(description);

        description.Add(
            "resourceIcon",
            "[img]res://Kyo/images/charui/power_gauge_text.png[/img]");
        
        description.Add(
            "comboIcon",
            "[img]res://Kyo/images/charui/combo_text.png[/img]");
    }
}