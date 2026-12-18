using BaseLib.Abstracts;
using BaseLib.Extensions;
using Herzal.HerzalCode.Extensions;
using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Herzal.HerzalCode.Enchantments;

public class EntropicEnergy : CustomEnchantmentModel
{
    public override bool CanEnchantCardType(CardType cardType) => cardType == CardType.Power;
  
    protected override IEnumerable<DynamicVar> CanonicalVars => [ new EnergyVar(1) ];
    
    protected override void OnEnchant() => Card.EnergyCost.UpgradeBy( -DynamicVars.Energy.IntValue );
    
    /*public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        if (card != Card)
        {
            modifiedCost = originalCost;
            return false;
        }
        modifiedCost = originalCost - DynamicVars.Energy.BaseValue;
        return true;
    }*/ //This is a global energy modifier and thus causes issues with Battering Ram
    
    protected override string CustomIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".EnchantmentImagePath();

}