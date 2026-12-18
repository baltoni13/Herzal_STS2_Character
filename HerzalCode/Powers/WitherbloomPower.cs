using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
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
    
    public override decimal ModifyDamageAdditive(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource, CardPlay? cardPlay)
    {
        if (target != Owner || !props.IsPoweredAttack()) //check if this entity was targeted and if the damage is attack damage
            return 0;
        return Amount;
    }

    public override async Task AfterModifyingDamageAmount(CardModel? cardSource)
    {
        if (cardSource != null && cardSource.Owner.Creature.GetPowerAmount<HoarfrostEffigyPower>() != 0)
            return;
        var internalData = GetInternalData<Data>();
        internalData.AmountWhenAttackStarted = Amount;
        if (internalData.AmountWhenAttackStarted % 2 == 1)
            internalData.AmountWhenAttackStarted++;
        await PowerCmd.ModifyAmount(new ThrowingPlayerChoiceContext(), this, -(internalData.AmountWhenAttackStarted / 2), null, null);
    }

    private class Data
    {
        public int AmountWhenAttackStarted;
    }
}