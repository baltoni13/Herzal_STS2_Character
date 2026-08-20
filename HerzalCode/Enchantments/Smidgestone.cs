using BaseLib.Abstracts;
using BaseLib.Extensions;
using Herzal.HerzalCode.Extensions;
using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Enchantments;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Herzal.HerzalCode.Enchantments;

public sealed class Smidgestone : CustomEnchantmentModel
{
    
    public override bool HasExtraCardText => true;
    
    private bool _usedThisTurn;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];
    
    private bool UsedThisTurn
    {
        get => _usedThisTurn;
        set
        {
            AssertMutable();
            _usedThisTurn = value;
        }
    }

    public override Task AfterCardDrawn(PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
    {
        if (UsedThisTurn || card != Card)
            return Task.CompletedTask;
        var additionalFromAssemblyRoom = 0;
        if (AssemblyRoomPower.EnchantmentsTriggeredThisTurn <
            Card.Owner.Creature.GetPowerAmount<AssemblyRoomPower>())
            additionalFromAssemblyRoom = DynamicVars.Cards.IntValue;
        AssemblyRoomPower.IncreaseCount();
        CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue + additionalFromAssemblyRoom, card.Owner);
        UsedThisTurn = true;
        Status = EnchantmentStatus.Disabled;
        return Task.CompletedTask;
    }

    public override Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        UsedThisTurn = false;
        Status = EnchantmentStatus.Normal;
        return Task.CompletedTask;
    }
    
    protected override string CustomIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".EnchantmentImagePath();
}