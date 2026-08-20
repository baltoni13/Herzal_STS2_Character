using BaseLib.Extensions;
using Herzal.HerzalCode.Enchantments;
using Herzal.HerzalCode.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace Herzal.HerzalCode.Potions;

public class MoltenSteel: HerzalPotion
{
    public override PotionRarity Rarity => PotionRarity.Rare;

    public override PotionUsage Usage => PotionUsage.CombatOnly;

    public override TargetType TargetType => TargetType.AnyPlayer;
    
    public override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromEnchantment<Burststone>();
    
    protected override Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        AssertValidForTargetedPotion(target);
        var enchantment = ModelDb.Enchantment<Burststone>();
        foreach (var card in PileType.Hand.GetPile(Owner).Cards.Where(c => enchantment.CanEnchant(c) && c.Type != CardType.Power).ToList())
            CardCmd.Enchant(enchantment.ToMutable(), card, 1);
        return Task.CompletedTask;
    }
}