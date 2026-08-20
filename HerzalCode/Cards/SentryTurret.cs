using Herzal.HerzalCode.Enchantments;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Herzal.HerzalCode.Cards;

public class SentryTurret() : HerzalCard(1,
    CardType.Skill, CardRarity.Rare,
    TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromEnchantment<Burststone>();
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var enchantment = ModelDb.Enchantment<Burststone>();
        for(var i = 1; i <= DynamicVars.Cards.IntValue; ++i)
        {
            var card = Owner.RunState.Rng.CombatCardSelection.NextItem(PileType.Discard.GetPile(Owner).Cards
                .Where(c => c.Type == CardType.Attack));
            if (card == null) 
                continue;
            if (enchantment.CanEnchant(card))
                CardCmd.Enchant(enchantment.ToMutable(), card, 1);
            if (IsUpgraded)
                card.EnergyCost.AddThisTurnOrUntilPlayed(-1);
            await CardPileCmd.Add(card, PileType.Hand);
        }
    }
}