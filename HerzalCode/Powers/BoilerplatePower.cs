using Herzal.HerzalCode.Cards;
using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Herzal.HerzalCode.Powers;
public class BoilerplatePower() : HerzalPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<ArmorPower>()
    ];
    
    protected override object InitInternalData() => new Data();

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        var internalData = GetInternalData<Data>();
        if (cardPlay.Card.Owner.Creature != Owner || (!cardPlay.Card.GainsBlock && cardPlay.Card is not TrainSteward))
        {
            internalData.IsArmorBeingSpent = false;
            return Task.CompletedTask;
        }
        internalData.ArmorSpent = cardPlay.Card.Owner.Creature.GetPowerAmount<ArmorPower>();
        internalData.IsArmorBeingSpent = true;
        return Task.CompletedTask;
    }
    
    public override Task BeforeAttack(AttackCommand command)
    {
        if (command.Attacker != Owner || !command.DamageProps.IsPoweredAttack() || Owner.GetPowerAmount<ExileFormPower>() == 0)
            return Task.CompletedTask;
        var internalData = GetInternalData<Data>();
        internalData.ArmorSpent = Owner.GetPowerAmount<ArmorPower>();
        internalData.IsArmorBeingSpent = true;
        return Task.CompletedTask;
    }
    
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var internalData = GetInternalData<Data>();
        if (!internalData.IsArmorBeingSpent)
            return;
        await CreatureCmd.GainBlock(Owner, Amount * (int) (internalData.ArmorSpent / 3), ValueProp.Unpowered, null);
    }
    
    private class Data
    {
        public int ArmorSpent;
        public bool IsArmorBeingSpent;
    }
}