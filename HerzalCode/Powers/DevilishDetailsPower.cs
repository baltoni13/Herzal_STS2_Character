using Herzal.HerzalCode.Powers;
using Herzal.HerzalCode.Singletons;
using MegaCrit.Sts2.Core.Combat.History;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;

namespace Herzal.HerzalCode.Powers;

public class DevilishDetailsPower() : HerzalPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override Task AfterCombatEnd(CombatRoom room)
    {
        if (Owner.Player == null || TookDamageThisCombatSingleton.DidCreatureTakeDamage(Owner)) 
            return Task.CompletedTask;
        for(int i = 1; i <= Amount; ++i)
        {
                var relic = RelicFactory.PullNextRelicFromFront(Owner.Player, RelicRarity.Common).ToMutable();
                if(relic.Rarity == RelicRarity.Common)
                    room.AddExtraReward(Owner.Player, new RelicReward(relic, Owner.Player));
        }
        return Task.CompletedTask;
    }
}