using Herzal.HerzalCode.Enchantments;
using Herzal.HerzalCode.Relics;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;

namespace Herzal.HerzalCode.Powers;

public class AssemblyRoomPower() : HerzalPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public static int EnchantmentsTriggeredThisTurn { get; set; }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if(EnchantmentsTriggeredThisTurn >= Amount || cardPlay.Card.Owner.Creature != Owner)
            return;
        if (cardPlay.Card.Enchantment == ModelDb.Enchantment<Burststone>())
            IncreaseCount();
        if (cardPlay.Card.Enchantment == ModelDb.Enchantment<Emberstone>())
        {
            IncreaseCount();
            await PlayerCmd.GainEnergy(1, cardPlay.Card.Owner);
        }
    }
    
    public static void IncreaseCount()
    {
        EnchantmentsTriggeredThisTurn++;
    }

    public override Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side == CombatSide.Player)
            return Task.CompletedTask;
        EnchantmentsTriggeredThisTurn = 0;
        return Task.CompletedTask;
    }
}