using Herzal.HerzalCode.Cards;
using Herzal.HerzalCode.Enchantments;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Herzal.HerzalCode.Powers;
public class SalvageMachinePower() : HerzalPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner))
            return;
        var enchantment = ModelDb.Enchantment<Speedstone>();
        if (Owner.Player != null)
        {
            var cards = ScrapMetal.Create(Owner.Player, Amount, CombatState);
            foreach (var card in cards)
                if(enchantment.CanEnchant(card))
                    CardCmd.Enchant<Speedstone>(card, 1);
            CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Discard, Owner.Player));
        }
        await Cmd.Wait(0.5f);
    }
}