using BaseLib.Abstracts;
using BaseLib.Extensions;
using Herzal.HerzalCode.Extensions;
using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Herzal.HerzalCode.Enchantments;

public sealed class PyreHeart : CustomEnchantmentModel
{
    public override bool HasExtraCardText => true;
    
    public override bool CanEnchantCardType(CardType cardType) => cardType == CardType.Attack;
  
    protected override IEnumerable<DynamicVar> CanonicalVars => [ new CalculationBaseVar(2) ];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.Fatal)];
    
    private bool _enchantedAttackIsKilling;
    private bool EnchantedAttackIsKilling
    {
        get => _enchantedAttackIsKilling;
        set
        {
            AssertMutable();
            _enchantedAttackIsKilling = value;
        }
    }

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        EnchantedAttackIsKilling = cardPlay.Card == Card;
        return Task.CompletedTask;
    }

    public override Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        EnchantedAttackIsKilling = false;
        return Task.CompletedTask;
    }

    public override Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature, CardModel? source, bool wasRemovalPrevented,
        float deathAnimLength)
    {
        if (!EnchantedAttackIsKilling || !creature.Powers.All(p => p.ShouldOwnerDeathTriggerFatal()))
            return Task.CompletedTask;
        var totalDamageIncrease = DynamicVars.CalculationBase.IntValue;
        Amount += totalDamageIncrease;
        if (Card.DeckVersion != null) 
            Card.DeckVersion.Enchantment!.Amount += totalDamageIncrease;
        return Task.CompletedTask;
    }

    public override decimal EnchantDamageAdditive(decimal originalDamage, ValueProp props)
    {
        return (Amount - 1);
    }
    
    protected override string CustomIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".EnchantmentImagePath();
}