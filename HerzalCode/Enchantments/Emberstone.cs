using BaseLib.Abstracts;
using BaseLib.Extensions;
using Herzal.HerzalCode.Extensions;
using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Herzal.HerzalCode.Enchantments;

public sealed class Emberstone: CustomEnchantmentModel
{
    public override bool HasExtraCardText => true;
  
    protected override IEnumerable<DynamicVar> CanonicalVars => [ new EnergyVar(1) ];

    public override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay? cardPlay)
    { 
        await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Card.Owner);
    }
  
    protected override string CustomIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".EnchantmentImagePath();
}