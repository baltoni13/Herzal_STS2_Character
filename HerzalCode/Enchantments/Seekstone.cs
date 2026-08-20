using BaseLib.Abstracts;
using BaseLib.Extensions;
using HarmonyLib;
using Herzal.HerzalCode.Extensions;
using Herzal.HerzalCode.Singletons;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Herzal.HerzalCode.Enchantments;

public sealed class Seekstone : CustomEnchantmentModel
{
    public override bool HasExtraCardText => true;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if(cardPlay.Card != Card)
            return;
        var list = PileType.Hand.GetPile(cardPlay.Card.Owner).Cards.Where(c => c.Enchantment is Seekstone).ToList();
        foreach (var card in list)
        {
            if (SeekstoneCollectionSingleton.WasAutoPlayedThisTurn(card))
                continue;
            SeekstoneCollectionSingleton.AddCardToList(card);
            await CardCmd.AutoPlay(choiceContext, card, null);
        }
        if (!SeekstoneCollectionSingleton.WasAutoPlayedThisTurn(Card))
            await SeekstoneCollectionSingleton.ClearList();
    }
    
    protected override string CustomIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".EnchantmentImagePath();
}