using BaseLib.Abstracts;
using BaseLib.Extensions;
using Herzal.HerzalCode.Extensions;
using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Enchantments;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Herzal.HerzalCode.Enchantments;

public sealed class Holystone : CustomEnchantmentModel
{
    
    public override bool HasExtraCardText => true;
    
    private bool _usedThisCombat;
    private bool UsedThisCombat
    {
        get => _usedThisCombat;
        set
        {
            AssertMutable();
            _usedThisCombat = value;
        }
    }
    
    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (UsedThisCombat || cardPlay.Card != Card)
            return Task.CompletedTask;
        UsedThisCombat = true;
        Status = EnchantmentStatus.Disabled;
        var additionalFromAssemblyRoom = 0;
        if (AssemblyRoomPower.EnchantmentsTriggeredThisTurn <
            Card.Owner.Creature.GetPowerAmount<AssemblyRoomPower>())
            additionalFromAssemblyRoom = 1;
        AssemblyRoomPower.IncreaseCount();
        CreatureCmd.Heal(cardPlay.Card.Owner.Creature, 1 + additionalFromAssemblyRoom);
        return Task.CompletedTask;
    }
    
    protected override string CustomIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".EnchantmentImagePath();
}