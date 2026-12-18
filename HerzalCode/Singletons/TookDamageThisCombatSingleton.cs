using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;

namespace Herzal.HerzalCode.Singletons;

public abstract class TookDamageThisCombatSingleton(): CustomSingletonModel(HookType.Combat)
{
    private static readonly Dictionary<int, Creature>
        CreaturesWhoTookDamage = new();
    
    public override Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props,
        Creature? dealer, CardModel? cardSource)
    {
        if( result.UnblockedDamage > 0 && target.Side == CombatSide.Player && props.IsPoweredAttack() )
            CreaturesWhoTookDamage.Add(CreaturesWhoTookDamage.Count + 1, target);
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        CreaturesWhoTookDamage.Clear();
        return Task.CompletedTask;
    }
    
    public static bool DidCreatureTakeDamage(Creature creature)
    {
        return CreaturesWhoTookDamage.ContainsValue(creature);
    }
}