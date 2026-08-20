using BaseLib.Abstracts;
using BaseLib.Extensions;
using Herzal.HerzalCode.Extensions;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Herzal.HerzalCode.Enchantments;

public sealed class PyreHeart : CustomEnchantmentModel
{
    public override bool HasExtraCardText => true;
    
    public override bool CanEnchantCardType(CardType cardType) => cardType == CardType.Attack;
  
    protected override IEnumerable<DynamicVar> CanonicalVars => [ new DamageVar(2, ValueProp.Move) ];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.Fatal)];
    
    public override Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        if (command.ModelSource != Card)
            return Task.CompletedTask;
        foreach(var list in command.Results)
            foreach (var target in list)
            { 
                var shouldTriggerFatal = target.Receiver.Powers.All(p => p.ShouldOwnerDeathTriggerFatal());
                if (!shouldTriggerFatal || !command.Results.SelectMany(r => r)
                        .Any((Func<DamageResult, bool>)(r => r.WasTargetKilled)))
                continue;
                if (Card.DynamicVars.Values.OfType<DamageVar>().Any())
                {
                    Card.DynamicVars.Damage?.UpgradeValueBy(DynamicVars.Damage.BaseValue);
                    Card.DeckVersion?.DynamicVars.Damage?.UpgradeValueBy(DynamicVars.Damage.BaseValue);
                }
                if (Card.DynamicVars.Values.OfType<CalculationBaseVar>().Any())
                {
                    Card.DynamicVars.CalculationBase?.UpgradeValueBy(DynamicVars.Damage.BaseValue);
                    Card.DeckVersion?.DynamicVars.CalculationBase?.UpgradeValueBy(DynamicVars.Damage.BaseValue);
                }
            }
        return Task.CompletedTask;
    }
    
    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card != Card)
            return Task.CompletedTask;
        Amount += 2;
        if (Card.DeckVersion != null) 
            Card.DeckVersion.Enchantment!.Amount += 2;
        return Task.CompletedTask;
    }

    public override decimal EnchantDamageAdditive(decimal originalDamage, ValueProp props)
    {
        return (Amount - 1);
    }

    protected override string CustomIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".EnchantmentImagePath();
}