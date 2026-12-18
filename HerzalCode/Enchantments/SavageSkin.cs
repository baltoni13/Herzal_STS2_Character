using BaseLib.Abstracts;
using BaseLib.Extensions;
using Herzal.HerzalCode.Extensions;
using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Herzal.HerzalCode.Enchantments;

public class SavageSkin : CustomEnchantmentModel
{
    
    public override bool HasExtraCardText => true;
    
    public override bool CanEnchantCardType(CardType cardType) => cardType == CardType.Skill;
  
    protected override IEnumerable<DynamicVar> CanonicalVars => [ new PowerVar<ArmorPower>(4) ];

    public override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay? cardPlay)
    {
        await PowerCmd.Apply<ArmorPower>(choiceContext, Card.Owner.Creature,
            DynamicVars.Power<ArmorPower>().BaseValue, Card.Owner.Creature, Card);
    }
    
    protected override string CustomIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".EnchantmentImagePath();
}