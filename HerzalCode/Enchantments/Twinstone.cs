using BaseLib.Abstracts;
using BaseLib.Extensions;
using Herzal.HerzalCode.Extensions;
using Herzal.HerzalCode.Singletons;
using MegaCrit.Sts2.Core.HoverTips;

namespace Herzal.HerzalCode.Enchantments;

public sealed class Twinstone : CustomEnchantmentModel
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [ HoverTipFactory.FromKeyword(HerzalCardKeyword.Spellchain) ];

    protected override void OnEnchant() => Card.AddKeyword(HerzalCardKeyword.Spellchain);
    
    protected override string CustomIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".EnchantmentImagePath();
}