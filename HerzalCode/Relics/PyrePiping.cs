using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Herzal.HerzalCode.Relics;

public class PyrePiping() : HerzalRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Rare;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];
    
    private bool _anyBlockAtTurnStart;
    
    private bool AnyBlockAtTurnStart
    {
        get => _anyBlockAtTurnStart;
        set
        {
            AssertMutable();
            _anyBlockAtTurnStart = value;
        }
    }
    
    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if(participants.Contains(Owner.Creature))
            AnyBlockAtTurnStart = Owner.Creature.Block > 0;
        await Task.CompletedTask;
    }

    public override decimal ModifyHandDrawLate(Player player, decimal count)
    {
        if (!AnyBlockAtTurnStart || player != Owner)
            return count;
        Flash();
        return count + DynamicVars.Cards.IntValue;
    }
}