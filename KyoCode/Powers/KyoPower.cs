using BaseLib.Abstracts;
using BaseLib.Extensions;
using Kyo.KyoCode.Extensions;
using Godot;

namespace Kyo.KyoCode.Powers;

public abstract class KyoPower : CustomPowerModel
{
    //Loads from Kyo/images/powers/your_power.png
    public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();
    public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();
}