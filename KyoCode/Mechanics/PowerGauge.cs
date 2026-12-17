using System;
using BaseLib.Abstracts;

namespace Kyo.KyoCode.Mechanics;

public class PowerGauge() : BasicCustomResource("KYO_POWER_GAUGE")
{
    public const int Maximum = 10;

    public override int Amount
    {
        get => base.Amount;
        set => base.Amount = Math.Clamp(value, 0, Maximum);
    }

    public override string IconPath =>
        "res://Kyo/images/charui/power_gauge_text.png";

    public override string TexturePath =>
        "res://Kyo/images/charui/power_gauge_ui.png";

    public override bool ApplySharedModification => false;
    
    public override bool ShouldShowDisplay() =>
        Owner?.Character is Kyo.KyoCode.Character.Kyo;

}