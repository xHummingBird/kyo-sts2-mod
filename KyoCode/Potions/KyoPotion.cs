using BaseLib.Abstracts;
using BaseLib.Utils;
using Kyo.KyoCode.Character;

namespace Kyo.KyoCode.Potions;

[Pool(typeof(KyoPotionPool))]
public abstract class KyoPotion : CustomPotionModel;