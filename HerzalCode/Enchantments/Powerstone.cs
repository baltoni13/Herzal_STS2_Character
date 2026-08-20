using BaseLib.Abstracts;
using BaseLib.Extensions;
using Herzal.HerzalCode.Extensions;
using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Herzal.HerzalCode.Enchantments;

public sealed class Powerstone : CustomEnchantmentModel
{
    public override bool HasExtraCardText => true;
    
    public override bool CanEnchantCardType(CardType cardType) => cardType == CardType.Attack;
  
    protected override IEnumerable<DynamicVar> CanonicalVars => [ new DamageVar(5, ValueProp.Move) ];

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card != Card)
            return Task.CompletedTask;
        var additionalFromAssemblyRoom = 0;
        if (AssemblyRoomPower.EnchantmentsTriggeredThisTurn <
            Card.Owner.Creature.GetPowerAmount<AssemblyRoomPower>())
            additionalFromAssemblyRoom = DynamicVars.Damage.IntValue;
        AssemblyRoomPower.IncreaseCount();
        if (cardPlay.Card.CombatState != null)
            DamageCmd.Attack(DynamicVars.Damage.BaseValue + additionalFromAssemblyRoom).WithHitCount(1).FromCard(cardPlay.Card)
                .TargetingRandomOpponents(cardPlay.Card.CombatState).WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
        return Task.CompletedTask;
    }
    
    protected override string CustomIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".EnchantmentImagePath();
}