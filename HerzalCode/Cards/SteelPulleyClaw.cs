using Herzal.HerzalCode.Enchantments;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using static MegaCrit.Sts2.Core.Entities.Cards.PileType;

namespace Herzal.HerzalCode.Cards;

public class SteelPulleyClaw() : HerzalCard(1,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromEnchantment<Smidgestone>();
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var enchantment = ModelDb.Enchantment<Smidgestone>();
        var count = DynamicVars.Cards.IntValue;
        var drawPile = Draw.GetPile(Owner);
        if (drawPile.Cards.Count == 0)
            await CardPileCmd.ShuffleIfNecessary(choiceContext, Owner);
        else if (drawPile.Cards.Count < count && Discard.GetPile(Owner).Cards.Any())
        {
            var alreadyInDraw = drawPile.Cards.ToList();
            await CardPileCmd.Shuffle(choiceContext, Owner);
            await CardPileCmd.Add(alreadyInDraw.Where((Func<CardModel, bool>) (c => c.Pile == drawPile)).Reverse(), drawPile, CardPilePosition.Top, skipVisuals: true);
        }
        var topCards = drawPile.Cards.Take(count).ToList();
            foreach (var card in topCards.Where(enchantment.CanEnchant))
                CardCmd.Enchant(enchantment.ToMutable(), card, 1);
        await CardPileCmd.Draw(choiceContext, 1, Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}