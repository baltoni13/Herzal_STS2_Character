using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;

namespace Herzal.HerzalCode.Powers;

public class DevilishDetailsPower() : HerzalPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props,
        Creature? dealer, CardModel? cardSource)
    {
        if (target != Owner || result.UnblockedDamage <= 0 || !props.IsPoweredAttack())
            return Task.CompletedTask;
        PowerCmd.Remove(this);
        Flash();
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        if (Owner.Player == null) 
            return Task.CompletedTask;
        for(int i = 1; i <= Amount; ++i)
        {
                //var relic = RelicFactory.PullNextRelicFromFront(Owner.Player, RelicRarity.Common).ToMutable();
                room.AddExtraReward(Owner.Player, new RelicReward(Owner.Player));
        }
        return Task.CompletedTask;
    }
}