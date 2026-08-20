using Herzal.HerzalCode.Enchantments;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace Herzal.HerzalCode.Cards;

public class SpikedriverSpider() : HerzalCard(1,
    CardType.Skill, CardRarity.Common,
    TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromEnchantment<Burststone>();
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var enchantment = ModelDb.Enchantment<Burststone>();
        var cardModel = (await CardPileCmd.Draw(choiceContext, 1, Owner)).FirstOrDefault();
        if (cardModel == null || !enchantment.CanEnchant(cardModel))
            return;
        CardCmd.Enchant(enchantment.ToMutable(), cardModel, 1);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}