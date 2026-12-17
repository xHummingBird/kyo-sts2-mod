using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;

namespace Kyo.KyoCode.Extensions;

public static class KyoStaticHoverTips
{
    public static readonly IHoverTip ComboHits =
        new HoverTip(
            new LocString(
                "static_hover_tips",
                "KYO_COMBO_HITS.title"),
            new LocString(
                "static_hover_tips",
                "KYO_COMBO_HITS.description"));

    public static readonly IHoverTip PowerGauge =
        new HoverTip(
            new LocString(
                "static_hover_tips",
                "KYO_POWER_GAUGE.title"),
            new LocString(
                "static_hover_tips",
                "KYO_POWER_GAUGE.description"));

    public static readonly IHoverTip Combo =
        new HoverTip(
            new LocString(
                "static_hover_tips",
                "KYO_COMBO.title"),
            new LocString(
                "static_hover_tips",
                "KYO_COMBO.description"));

    public static readonly IHoverTip ComboFinisher =
        new HoverTip(
            new LocString(
                "static_hover_tips",
                "KYO_COMBO_FINISHER.title"),
            new LocString(
                "static_hover_tips",
                "KYO_COMBO_FINISHER.description"));
}