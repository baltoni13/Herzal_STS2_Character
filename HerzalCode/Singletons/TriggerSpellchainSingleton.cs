using BaseLib.Abstracts;
using Herzal.HerzalCode.Cards;
using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Herzal.HerzalCode.Singletons;

public class TriggerSpellchainSingleton(): CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Keywords.Contains(HerzalCardKeyword.Spellchain))
        {
            var clone = cardPlay.Card.CreateClone();
            CardCmd.ApplyKeyword(clone, CardKeyword.Ethereal);
            CardCmd.ApplyKeyword(clone, CardKeyword.Exhaust);
            CardCmd.RemoveKeyword(clone, HerzalCardKeyword.Spellchain);
            await CardPileCmd.AddGeneratedCardToCombat(clone, PileType.Hand, cardPlay.Card.Owner);
        }
    }
}