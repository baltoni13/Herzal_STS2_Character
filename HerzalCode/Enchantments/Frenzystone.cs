using BaseLib.Abstracts;
using BaseLib.Extensions;
using Herzal.HerzalCode.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Herzal.HerzalCode.Enchantments;

public sealed class Frenzystone : CustomEnchantmentModel
{
    public override bool HasExtraCardText => true;
  
    protected override IEnumerable<DynamicVar> CanonicalVars => [ new("Times", 1) ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [ HoverTipFactory.Static(StaticHoverTip.ReplayDynamic, DynamicVars["Times"]) ];

    public override int EnchantPlayCount(int originalPlayCount)
    {
        return originalPlayCount + DynamicVars["Times"].IntValue;
    }

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card != Card)
            return Task.CompletedTask;
        CardCmd.ClearEnchantment(cardPlay.Card);
        if (cardPlay.Card.CombatState == null) return Task.CompletedTask;
        var list = cardPlay.Card.CombatState.GetTeammatesOf(cardPlay.Card.Owner.Creature).Where(c =>
            c is { IsAlive: true, IsPlayer: true } && c.Player != cardPlay.Card.Owner &&
            DiscardPileHasCardsToEnchant(c.Player)).ToList();
        if (list.Count == 0)
            return Task.CompletedTask;
        var player = cardPlay.Card.Owner.RunState.Rng.CombatTargets.NextItem(list)?.Player;
        var enchantment = ModelDb.Enchantment<Frenzystone>();
        if (player == null) return Task.CompletedTask;
        var card = cardPlay.Card.Owner.RunState.Rng.CombatCardSelection.NextItem(PileType.Discard.GetPile(player).Cards
            .Where(enchantment.CanEnchant).ToList());
        if (card == null) return Task.CompletedTask;
        CardCmd.Enchant<Frenzystone>(card, 1);
        CardCmd.Preview(card);

        return Task.CompletedTask;
    }

    private static bool DiscardPileHasCardsToEnchant(Player? player)
    {
        var enchantment = ModelDb.Enchantment<Frenzystone>();
        if (player == null) return false;
        var list = PileType.Discard.GetPile(player).Cards.Where(enchantment.CanEnchant).ToList();
        return list.Count != 0;
    }
    
    protected override string CustomIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".EnchantmentImagePath();
}