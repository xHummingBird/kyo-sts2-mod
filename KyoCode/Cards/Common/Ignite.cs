using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using Kyo.KyoCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;

namespace Kyo.KyoCode.Cards.Common;

public class Ignite() : KyoCard(
    1,
    CardType.Skill,
    CardRarity.Common,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<BurnPower>(4m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<BurnPower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(
            cardPlay.Target,
            nameof(cardPlay.Target));

        // VANILLA STS2 FIRE SFX
        SfxCmd.Play(
            "event:/sfx/characters/attack_fire");

        // VANILLA STS2 FIRE VFX
        var room = NCombatRoom.Instance;

        if (room != null)
        {
            var vfx =
                NGroundFireVfx.Create(cardPlay.Target);

            if (vfx != null)
            {
                room.CombatVfxContainer
                    .AddChildSafely(vfx);
            }
        }

        // APPLY BURN
        await PowerCmd.Apply<BurnPower>(
            choiceContext,
            cardPlay.Target,
            DynamicVars["BurnPower"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["BurnPower"].UpgradeValueBy(2m);
    }
}