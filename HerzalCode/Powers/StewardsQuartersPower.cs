using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Herzal.HerzalCode.Powers;

public class StewardsQuartersPower() : HerzalPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [ HoverTipFactory.Static(StaticHoverTip.ReplayStatic), HoverTipFactory.FromKeyword(CardKeyword.Exhaust) ];
    
    public override CardLocation ModifyCardPlayResultLocation(
        CardModel card,
        bool isAutoPlay,
        ResourceInfo resources,
        CardLocation location)
    {
        if (card.Owner.Creature != Owner || card.Type != CardType.Attack)
            return location;
        location.pileType = PileType.Exhaust;
        return location;
    }
    //Issues with Assembly Room
    
    public override Task AfterModifyingCardPlayResultLocation(
        CardModel card,
        CardLocation cardLocation)
    {
        Flash();
        return Task.CompletedTask;
    }
    
    public override Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
        PowerModel power,
        decimal amount,
        Creature? applier,
        CardModel? cardSource)
    {
        if (power is not StewardsQuartersPower || power.Owner != Owner)
            return Task.CompletedTask;
        var player = Owner.Player;
        object? obj;
        if (player == null)
        {
            obj = null;
        }
        else
        {
            var playerCombatState = player.PlayerCombatState;
            obj = playerCombatState?.AllCards;
        }
        obj ??= Array.Empty<CardModel>();
        foreach (var card in (IEnumerable<CardModel>) obj)
            TryAddReplays(card, (int) amount);
        return Task.CompletedTask;
    }
    
    public override Task AfterCardEnteredCombat(CardModel card)
    {
        if (card.IsClone)
            return Task.CompletedTask;
        TryAddReplays(card, Amount);
        return Task.CompletedTask;
    }
    
    public override Task AfterRemoved(Creature oldOwner)
    {
        var player = oldOwner.Player;
        object? obj;
        if (player == null)
        {
            obj = null;
        }
        else
        {
            var playerCombatState = player.PlayerCombatState;
            obj = playerCombatState?.AllCards;
        }
        obj ??= Array.Empty<CardModel>();
        foreach (var cardModel in (IEnumerable<CardModel>) obj)
        {
            if (cardModel.Type == CardType.Attack)
                cardModel.BaseReplayCount -= Amount;
        }
        return Task.CompletedTask;
    }
    
    private void TryAddReplays(CardModel card, int amount)
    {
        if (card.Owner != Owner.Player || card.Type != CardType.Attack)
            return;
        card.BaseReplayCount += amount;
    }
}