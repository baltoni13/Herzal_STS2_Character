using BaseLib.Abstracts;
using BaseLib.Extensions;
using Herzal.HerzalCode.Extensions;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Herzal.HerzalCode.Enchantments;

public sealed class Smolderstone : CustomEnchantmentModel
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [ HoverTipFactory.FromKeyword(CardKeyword.Exhaust) ];
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [ new EnergyVar(2) ];
    
    protected override void OnEnchant()
    {
        Card.AddKeyword(CardKeyword.Exhaust);
        Card.EnergyCost.UpgradeBy( -DynamicVars.Energy.IntValue );
    }
    
    /*public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        if (card != Card)
        {
            modifiedCost = originalCost;
            return false;
        }
        modifiedCost = originalCost - DynamicVars.Energy.BaseValue;
        return true;
    }*/ //This is a global energy modifier and thus can cause issues with Battering Ram
    
    protected override string CustomIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".EnchantmentImagePath();
}