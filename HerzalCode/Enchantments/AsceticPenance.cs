using BaseLib.Abstracts;
using BaseLib.Extensions;
using Herzal.HerzalCode.Extensions;

namespace Herzal.HerzalCode.Enchantments;

public sealed class AsceticPenance : CustomEnchantmentModel
{
    protected override void OnEnchant() => Card.EnergyCost.UpgradeBy(2);
    
    protected override string CustomIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".EnchantmentImagePath();
}