using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Herzal.HerzalCode.Powers;

public class WitherbloomPower() : HerzalPower
{
    public override PowerType Type =>
        PowerType.Debuff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
    protected override object InitInternalData() => new Data();
    
    public override Decimal ModifyDamageAdditive(
        Creature? target,
        Decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (target != Owner || !props.IsPoweredAttack()) //check if this entity was targeted and if the damage is attack damage
            return 0;
        return Amount;
    }

    public override async Task AfterModifyingDamageAmount(CardModel? cardSource)
    {
        var internalData = GetInternalData<Data>();
        internalData.amountWhenAttackStarted = Amount;
        if (internalData.amountWhenAttackStarted % 2 == 1)
            internalData.amountWhenAttackStarted++;
        await PowerCmd.ModifyAmount(null!, (PowerModel)this, -((internalData.amountWhenAttackStarted) / 2), null, null);
    }

    private class Data
    {
        public int amountWhenAttackStarted;
    }
}