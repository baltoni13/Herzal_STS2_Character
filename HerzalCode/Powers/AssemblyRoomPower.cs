using Herzal.HerzalCode.Enchantments;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Herzal.HerzalCode.Powers;

public class AssemblyRoomPower() : HerzalPower
{
    public override int DisplayAmount => Math.Max(0, 5 - CardsPlayedThisTurn);
    
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new("CardPlay", 5)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromEnchantment<Burststone>();
    protected override object InitInternalData() => new Data();
    
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        Data data;
        if (cardPlay.Card.Owner != Owner.Player)
            return;
        data = GetInternalData<Data>();
        if (data.alreadyActivatedThisTurn)
            return;
        InvokeDisplayAmountChanged();
        if (CardsPlayedThisTurn < 5)
            return;
        data.alreadyActivatedThisTurn = true;
        await Cmd.Wait(0.5f);
        var enchantment = ModelDb.Enchantment<Burststone>();
        var count = Amount;
        var drawPile = PileType.Draw.GetPile(Owner.Player);
        if (drawPile.Cards.Count == 0)
            await CardPileCmd.ShuffleIfNecessary(choiceContext, Owner.Player);
        else if (drawPile.Cards.Count < count && PileType.Discard.GetPile(Owner.Player).Cards.Any())
        {
            var alreadyInDraw = drawPile.Cards.ToList();
            await CardPileCmd.Shuffle(choiceContext, Owner.Player);
            await CardPileCmd.Add(alreadyInDraw.Where((Func<CardModel, bool>) (c => c.Pile == drawPile)).Reverse(), drawPile, CardPilePosition.Top, skipVisuals: true);
        }
        var topCards = drawPile.Cards.Take(count).ToList();
        foreach (var card in topCards.Where(enchantment.CanEnchant))
            CardCmd.Enchant(enchantment.ToMutable(), card, 1);
    }
    
    public override Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner))
            return Task.CompletedTask;
        GetInternalData<Data>().alreadyActivatedThisTurn = false;
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }
    
    public override Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!participants.Contains(Owner))
            return Task.CompletedTask;
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }
    
    private int CardsPlayedThisTurn => CombatManager.Instance.History.CardPlaysFinished.Count(c =>
                c.HappenedThisTurn(Owner.CombatState) && c.CardPlay.Player == Owner.Player);
    
    private class Data
    {
        public bool alreadyActivatedThisTurn;
    }
}