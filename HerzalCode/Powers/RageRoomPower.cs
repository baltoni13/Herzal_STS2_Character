using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Herzal.HerzalCode.Powers;

public class RageRoomPower() : HerzalPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
    protected override object InitInternalData() => new Data();

    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        var internalData = GetInternalData<Data>();
        if(participants.Contains(Owner))
            internalData.BlockAtTurnStart = Owner.Block > 0;
        await Task.CompletedTask;
    }

    public override async Task AfterBlockCleared(Creature creature)
    {
        var internalData = GetInternalData<Data>();
        if (!internalData.BlockAtTurnStart || creature != Owner)
            return;
        await PowerCmd.Apply<StrengthPower>(null!, Owner, Amount, Owner, null);
    }

    private class Data
    {
        public bool BlockAtTurnStart;
    }
}