using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using Kyo.KyoCode.Cards.Common;

namespace Kyo.KyoCode.Powers;

public class ProjectileReflectPower : CustomTemporaryPowerModel
{
    public override AbstractModel OriginModel => ModelDb.Card<ProjectileReflect>();
}
