using System.Buffers;
using BaseLib.Abstracts;
using BaseLib.Extensions;
using Herzal.HerzalCode.Extensions;
using Herzal.HerzalCode.Powers;
using Herzal.HerzalCode.Relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Relics;

namespace Herzal.HerzalCode.Enchantments;

public sealed class Burststone : CustomEnchantmentModel
{
  public override bool HasExtraCardText => true;
  
  protected override IEnumerable<DynamicVar> CanonicalVars => [ new("Times", 1) ];

  protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [ HoverTipFactory.Static(StaticHoverTip.ReplayDynamic, DynamicVars["Times"]) ];

  public override int EnchantPlayCount(int originalPlayCount)
  {
    int additionalFromTuningGear = 0, additionalFromAssemblyRoom = 0;
    if (Card.Owner.GetRelic<TuningGear>() != null)
      additionalFromTuningGear = 1;
    if (AssemblyRoomPower.EnchantmentsTriggeredThisTurn <
        Card.Owner.Creature.GetPowerAmount<AssemblyRoomPower>())
      additionalFromAssemblyRoom = 1;
    return originalPlayCount + DynamicVars["Times"].IntValue + additionalFromTuningGear + additionalFromAssemblyRoom;
  }

  public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
  {
    if (cardPlay.Card != Card)
      return Task.CompletedTask;
    CardCmd.ClearEnchantment(cardPlay.Card);
    return Task.CompletedTask;
  }
  
  protected override string CustomIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".EnchantmentImagePath();
}
