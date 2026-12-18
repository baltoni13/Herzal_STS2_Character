using Herzal.HerzalCode.Cards;
using Herzal.HerzalCode.Enchantments;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace Herzal.HerzalCode.Powers;
 
public class SalvageMachineUpgradedPower() : HerzalPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [.. HoverTipFactory.FromEnchantment<Speedstone>(), HoverTipFactory.FromCard<ScrapMetal>(true)];
    
    private bool _cardExhaustedThisTurn;

    private bool CardExhaustedThisTurn
    {
        get => _cardExhaustedThisTurn;
        set
        {
            AssertMutable();
            _cardExhaustedThisTurn = value;
        }
    }
    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner))
            return;
        if(CardExhaustedThisTurn)
        {
            var enchantment = ModelDb.Enchantment<Speedstone>();
            if (Owner.Player != null)
            {
                var cards = ScrapMetal.Create(Owner.Player, Amount, CombatState).ToList();
                foreach (var card in cards)
                {
                    if (enchantment.CanEnchant(card))
                        CardCmd.Enchant<Speedstone>(card, 1);
                    CardCmd.Upgrade(card);
                }
                CardCmd.PreviewCardPileAdd(
                    await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Discard, Owner.Player));
            }
            await Cmd.Wait(0.5f);
        }
        CardExhaustedThisTurn = false;
    }

    public override Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (card.Owner.Creature != Owner)
            return Task.CompletedTask;
        CardExhaustedThisTurn = true;
        return Task.CompletedTask;
    }
}