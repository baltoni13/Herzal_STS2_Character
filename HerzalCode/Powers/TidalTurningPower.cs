using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Herzal.HerzalCode.Powers;

 
public class TidalTurningPower() : HerzalPower
{
    
    private const int _turnIncrement = 2;
    
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;
    
    protected override object InitInternalData() => new Data();
    
    public override int DisplayAmount => _turnIncrement - (GetInternalData<Data>().turnsElapsed + 1) % 2;

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        Data data;
        if (side != Owner.Side)
            return;
        data = GetInternalData<Data>();
        data.turnsElapsed += 1;
        int triggers = ( data.turnsElapsed + 1) / 2 - data.triggerCount;
        if (triggers > 0)
        {
            Flash();
            await PowerCmd.Apply<BlurPower>(new ThrowingPlayerChoiceContext(), Owner, 1, Owner, null);
            data.triggerCount += triggers;
        }
        InvokeDisplayAmountChanged();
    }
    
    private class Data
    {
        public int turnsElapsed;
        public int triggerCount;
    }
}