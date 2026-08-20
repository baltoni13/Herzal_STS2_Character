using BaseLib.Abstracts;
using BaseLib.Extensions;
using Herzal.HerzalCode.Extensions;
using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Herzal.HerzalCode.Enchantments;

public sealed class Freezestone : CustomEnchantmentModel
{
    public override bool HasExtraCardText => true;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [ HoverTipFactory.FromKeyword(CardKeyword.Retain) ];
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [ new EnergyVar(1) ];

    protected override void OnEnchant() => Card.AddKeyword(CardKeyword.Retain);
    
    public override Task AfterFlush(
        PlayerChoiceContext choiceContext,
        Player player,
        IReadOnlyCollection<CardModel> flushedCards,
        IReadOnlyCollection<CardModel> retainedCards)
    {
        var additionalFromAssemblyRoom = 0;
        if (player != Card.Owner)
            return Task.CompletedTask;
        var list = retainedCards.Where(c => !c.EnergyCost.CostsX && c.EnergyCost.GetWithModifiers(CostModifiers.Local) > 0).ToList();
        if (AssemblyRoomPower.EnchantmentsTriggeredThisTurn <
            Card.Owner.Creature.GetPowerAmount<AssemblyRoomPower>())
            additionalFromAssemblyRoom = DynamicVars.Energy.IntValue;
        if (!list.Contains(Card)) return Task.CompletedTask;
        Card.EnergyCost.AddUntilPlayed(-(DynamicVars.Energy.IntValue + additionalFromAssemblyRoom));
        AssemblyRoomPower.IncreaseCount();
        return Task.CompletedTask;
    }
    
    protected override string CustomIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".EnchantmentImagePath();
}