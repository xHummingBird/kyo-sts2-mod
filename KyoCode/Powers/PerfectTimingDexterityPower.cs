using BaseLib.Abstracts;
using BaseLib.Extensions;
using Kyo.KyoCode.Cards.Rare;
using Kyo.KyoCode.Extensions;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Kyo.KyoCode.Powers;

public class PerfectTimingDexterityPower :
    TemporaryDexterityPower,
    ICustomPower
{
    public override AbstractModel OriginModel =>
        ModelDb.Card<PerfectTiming>();

    protected override bool IsPositive => true;

    public string? CustomPackedIconPath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png"
            .BigPowerImagePath();

    public string? CustomBigIconPath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png"
            .BigPowerImagePath();

    public string? CustomBigBetaIconPath => null;
}