using BaseLib.Abstracts;
using BaseLib.Extensions;
using Herzal.HerzalCode.Extensions;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;

namespace Herzal.HerzalCode.Enchantments;

public sealed class Smolderstone : CustomEnchantmentModel
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [ HoverTipFactory.FromKeyword(CardKeyword.Exhaust) ];
    
    protected override void OnEnchant()
    {
        Card.AddKeyword(CardKeyword.Exhaust);
        Card.EnergyCost.UpgradeBy(-2);
    }
    
    protected override string CustomIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".EnchantmentImagePath();
}