using BaseLib.Abstracts;
using BaseLib.Extensions;
using Kyo.KyoCode.Cards.Common;
using Kyo.KyoCode.Extensions;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Kyo.KyoCode.Powers;

public class ProjectileReflectPower :
    TemporaryThornsPower,
    ICustomPower
{
    public override AbstractModel OriginModel =>
        ModelDb.Card<ProjectileReflect>();

    public string? CustomPackedIconPath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png"
            .BigPowerImagePath();

    public string? CustomBigIconPath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png"
            .BigPowerImagePath();

    public string? CustomBigBetaIconPath => null;
}