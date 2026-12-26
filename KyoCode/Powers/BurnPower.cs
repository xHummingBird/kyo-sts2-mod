using Godot;
using Kyo.KyoCode.Cards.Ancient;
using Kyo.KyoCode.Cards.Rare;
using Kyo.KyoCode.Relics;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;

namespace Kyo.KyoCode.Powers;

public sealed class BurnPower : KyoPower
{
    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override Color AmountLabelColor => PowerModel._normalAmountLabelColor;

    private int TriggerCount
    {
        get
        {
            IEnumerable<Creature> source = from c in base.Owner.CombatState.GetOpponentsOf(base.Owner)
                where c.IsAlive
                select c;
            return Math.Min(base.Amount, 1 + source.Sum((Creature a) => a.GetPowerAmount<EternalFlamePower>()));
        }
    }

    public int CalculateTotalDamageNextTurn()
    {
        decimal totalDamage = 0m;
        int triggerCount = TriggerCount;

        for (int i = 0; i < triggerCount; i++)
        {
            decimal damage = Amount - i;

            if (Owner.HasPower<TsumiyomiPower>())
                damage *= 2m;

            damage = Hook.ModifyDamage(
                Owner.CombatState.RunState,
                Owner.CombatState,
                Owner,
                null,
                damage,
                ValueProp.Unblockable | ValueProp.Unpowered,
                null,
                null,
                ModifyDamageHookType.All,
                CardPreviewMode.None,
                out IEnumerable<AbstractModel> _);

            totalDamage += damage;
        }

        return (int)totalDamage;
    }

    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (participants.Contains(Owner))
        {
            await Trigger();
        }
    }

    public async Task Trigger()
    {
        int iterations = TriggerCount;

        for (int i = 0; i < iterations; i++)
        {
            PlayBurnVfx();

            var damage = Amount;
            
            if (Owner.HasPower<TsumiyomiPower>())
                damage = Amount * 2;
                
            await CreatureCmd.Damage(
                new ThrowingPlayerChoiceContext(),
                Owner,
                damage,
                ValueProp.Unblockable | ValueProp.Unpowered,
                null,
                null);

            if (Owner.IsAlive)
            {
                await PowerCmd.Decrement(this);
            }
            else
            {
                await Cmd.CustomScaledWait(0.1f, 0.25f);
            }
        }
    }
    
    private void PlayBurnVfx()
    {
        var room = NCombatRoom.Instance;

        if (room == null)
            return;

        SfxCmd.Play("event:/sfx/characters/attack_fire");

        var vfx = NGroundFireVfx.Create(Owner);

        if (vfx != null)
        {
            room.CombatVfxContainer.AddChildSafely(vfx);
        }
    }
    
    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (target != Owner || Amount <= 0)
            return 1m;

        decimal bonus = 0m;

        // YAMIBARAI: +50%
        if (cardSource is Yamibarai)
            bonus += 0.5m;

        // TOTSUKA: +100%
        if (cardSource is Totsuka)
            bonus += 1m;

        // SCION OF THE SUN + KUSANAGI EMBLEM
        if (dealer != null && props.IsPoweredAttack())
        {
            int scionAmount =
                dealer.GetPowerAmount<ScionOfTheSunPower>();

            if (scionAmount > 0)
                bonus += scionAmount / 100m;

            if (dealer.Player.GetRelic<KusanagiEmblem>() != null)
            {
                bonus += 0.25m;
            }
        }

        return 1m + bonus;
    }
}