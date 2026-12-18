using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Herzal.HerzalCode.Cards;

public class BatteringRam() : HerzalCard(5,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<ArmorPower>()];
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(16, ValueProp.Move)];

    private decimal _maxEnergyCost;

    private decimal MaxEnergyCost
    {
        get => _maxEnergyCost;
        set
        {
            AssertMutable();
            _maxEnergyCost = value;
        }
    }
    
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    { 
        if (cardPlay.Target != null)
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
                .Execute(choiceContext);
        var armorToBeSpent = MaxEnergyCost - EnergyCost.GetWithModifiers(CostModifiers.All);
        //Need to check card isn't autoplayed before spending Armor!!!!
        await PowerCmd.ModifyAmount(choiceContext, Owner.Creature.GetPower<ArmorPower>()!, -armorToBeSpent,
            Owner.Creature, cardPlay.Card);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4);
    }
    
    public override bool TryModifyEnergyCostInCombatLate(
        CardModel card,
        decimal originalCost,
        out decimal modifiedCost)
    {
        if (card != this)
        {
            modifiedCost = originalCost;
            return false;
        }
        MaxEnergyCost = originalCost;
        modifiedCost = originalCost - Owner.Creature.GetPowerAmount<ArmorPower>();
        return true;
    }
    
    /*public override Task AfterCardEnteredCombat(CardModel card)
    {
        if (card != this || IsClone )
            return Task.CompletedTask;
        ReduceCostBy(Owner.Creature.GetPowerAmount<ArmorPower>());
        return Task.CompletedTask;
    }

    public override Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier,
        CardModel? cardSource)
    {
        if (power.Owner != Owner.Creature || power is not ArmorPower)
            return Task.CompletedTask;
        ReduceCostBy((int)amount);
        return Task.CompletedTask;
    }*/

    private void ReduceCostBy(int amount) => EnergyCost.AddThisCombat(-amount);
    
}