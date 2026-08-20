using Herzal.HerzalCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Herzal.HerzalCode.Powers;

public class ArmorPower() : HerzalPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
    protected override object InitInternalData() => new Data();

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.Static(StaticHoverTip.Block)
    ];
    
    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner.Creature != Owner || !cardPlay.Card.GainsBlock)
            return Task.CompletedTask;
        var internalData = GetInternalData<Data>();
        internalData.AmountWhenBlockGained = Amount;
        return Task.CompletedTask;
    }
    
    public override decimal ModifyBlockAdditive(
        Creature target,
        decimal block,
        ValueProp props,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
       
        if (cardSource != null)
        {
            if (cardSource.Owner.Creature != Owner)
                return 0;
        }
        else if (Owner != target)
            return 0;
        if (!props.IsPoweredCardOrMonsterMoveBlock())
            return 0;
        if (cardSource is Metallurgy) //check if the card played is Metallurgy
            return Amount * cardSource.DynamicVars.CalculationExtra.IntValue;
        return Amount;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var internalData = GetInternalData<Data>();
        if (!cardPlay.Card.GainsBlock)
            return;
        await PowerCmd.ModifyAmount(choiceContext, this, -internalData.AmountWhenBlockGained, null, null);
    }
    private class Data
    {
        public int AmountWhenBlockGained;
    }
}