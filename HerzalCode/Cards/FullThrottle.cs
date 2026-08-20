using Herzal.HerzalCode.Enchantments;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace Herzal.HerzalCode.Cards;

public class FullThrottle() : HerzalCard(2,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromEnchantment<Burststone>();

    protected override Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var enchantment = ModelDb.Enchantment<Burststone>();
        foreach (var card in PileType.Hand.GetPile(Owner).Cards.Where(c => enchantment.CanEnchant(c) && c.Type == CardType.Skill).ToList())
            CardCmd.Enchant(enchantment.ToMutable(), card, 1);
        return Task.CompletedTask;
    }

    protected override void OnUpgrade()
    {
        
        EnergyCost.UpgradeBy(-1);
    }
}