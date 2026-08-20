using BaseLib.Abstracts;
using BaseLib.Extensions;
using Herzal.HerzalCode.Extensions;
using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Herzal.HerzalCode.Enchantments;

public sealed class Speedstone : CustomEnchantmentModel
{
    public override bool HasExtraCardText => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2)];
    
    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if(cardPlay.Card != Card)
            return Task.CompletedTask;
        var additionalFromAssemblyRoom = 0;
        if (AssemblyRoomPower.EnchantmentsTriggeredThisTurn <
            Card.Owner.Creature.GetPowerAmount<AssemblyRoomPower>())
            additionalFromAssemblyRoom = DynamicVars.Cards.IntValue;
        AssemblyRoomPower.IncreaseCount();
        CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue + additionalFromAssemblyRoom, cardPlay.Card.Owner);
        return Task.CompletedTask;
    }

    protected override string CustomIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".EnchantmentImagePath();
}