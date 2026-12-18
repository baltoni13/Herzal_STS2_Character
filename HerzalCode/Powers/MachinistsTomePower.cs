using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Herzal.HerzalCode.Powers;

public class MachinistsTomePower() : HerzalPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    protected override IEnumerable<DynamicVar> CanonicalVars => [ new ("MaxBlockLoss", 15)];
    
    private decimal _blockLostThisTurn;
    
    private decimal BlockLostThisTurn
    {
        get => _blockLostThisTurn;
        set
        {
            AssertMutable();
            _blockLostThisTurn = value;
        }
    }

    public override decimal ModifyDamageCap(Creature? target, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (!CombatManager.Instance.IsInProgress || target != Owner ||
            Owner.Block < DynamicVars["MaxBlockLoss"].BaseValue - BlockLostThisTurn)
            return decimal.MaxValue;
        return DynamicVars["MaxBlockLoss"].BaseValue - BlockLostThisTurn;
    }

    public override Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (!CombatManager.Instance.IsInProgress || target != Owner)
            return Task.CompletedTask;
        BlockLostThisTurn += result.BlockedDamage;
        return Task.CompletedTask;
    }
    
    public override Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!participants.Contains(Owner))
            return Task.CompletedTask;
        BlockLostThisTurn = 0;
        PowerCmd.Decrement(this);
        return Task.CompletedTask;
    }
}