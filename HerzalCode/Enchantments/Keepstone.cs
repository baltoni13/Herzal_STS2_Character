using BaseLib.Abstracts;
using BaseLib.Extensions;
using Herzal.HerzalCode.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Herzal.HerzalCode.Enchantments;

public sealed class Keepstone : CustomEnchantmentModel
{
    public override bool CanEnchantCardType(CardType cardType) => cardType is CardType.Attack or CardType.Skill;
    public override bool HasExtraCardText => true;
    
    public override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay? cardPlay)
    {
        if (cardPlay != null && cardPlay.ResultPile != PileType.Exhaust && !cardPlay.Card.IsDupe) 
            CardPileCmd.Add(cardPlay.Card, PileType.Draw, CardPilePosition.Top);
        return Task.CompletedTask;
    }
    
    protected override string CustomIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".EnchantmentImagePath();
}