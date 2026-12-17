using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Kyo.KyoCode.Character;
using Kyo.KyoCode.Extensions;
using Godot;

namespace Kyo.KyoCode.Relics;

[Pool(typeof(KyoRelicPool))]
public abstract class KyoRelic : CustomRelicModel
{
    public override string PackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigRelicImagePath();

    protected override string PackedIconOutlinePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_outline.png".BigRelicImagePath();

    protected override string BigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigRelicImagePath();
}