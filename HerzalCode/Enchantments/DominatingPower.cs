using BaseLib.Abstracts;
using BaseLib.Extensions;
using Herzal.HerzalCode.Extensions;
using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Herzal.HerzalCode.Enchantments;

public class DominatingPower : CustomEnchantmentModel
{
    
    public override bool HasExtraCardText => true;
    
    public override bool CanEnchantCardType(CardType cardType) => cardType == CardType.Attack;
  
    protected override IEnumerable<DynamicVar> CanonicalVars => [ new PowerVar<WitherbloomPower>(5) ];

    public override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay? cardPlay)
    {
        if (Card.CombatState != null)
            foreach (var enemy in Card.CombatState.HittableEnemies)
                await PowerCmd.Apply<WitherbloomPower>(choiceContext, enemy,
                    DynamicVars.Power<WitherbloomPower>().BaseValue, Card.Owner.Creature, Card);
    }
    
    protected override string CustomIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".EnchantmentImagePath();
}