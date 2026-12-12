using BaseLib.Abstracts;
using Kyo.KyoCode.Extensions;
using Godot;

namespace Kyo.KyoCode.Character;

public class KyoPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => Kyo.Color;
    

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}