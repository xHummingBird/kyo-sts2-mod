using System;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using Kyo.KyoCode.Cards.Common;

namespace Kyo.KyoCode.Powers;

public sealed class ProjectileReflectPower : CustomTemporaryPowerModel
{
    public override AbstractModel OriginModel => ModelDb.Card<ProjectileReflect>();

    public override PowerModel InternallyAppliedPower => ModelDb.Power<ThornsPower>();

    protected override Func<PlayerChoiceContext, Creature, decimal, Creature?, CardModel?, bool, Task> ApplyPowerFunc =>
        (choiceContext, target, amount, applier, cardSource, silent) =>
            PowerCmd.Apply<ThornsPower>(choiceContext, target, amount, applier, cardSource, silent: silent);
}
