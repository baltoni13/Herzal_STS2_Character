using Herzal.HerzalCode.Powers;
using Herzal.HerzalCode.Singletons;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Herzal.HerzalCode.Cards;

public class StewardsQuarters() : HerzalCard(3,
    CardType.Power, CardRarity.Rare,
    TargetType.Self)
{
    protected override HashSet<CardTag> CanonicalTags => 
    [
        (CardTag)HerzalCardTag.Steward
    ];
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [ new("Times", 1) ];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [ HoverTipFactory.Static(StaticHoverTip.ReplayDynamic, DynamicVars["Times"]), HoverTipFactory.FromKeyword(CardKeyword.Exhaust) ];
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<StewardsQuartersPower>(choiceContext, Owner.Creature, DynamicVars["Times"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        //DynamicVars["Times"].UpgradeValueBy(1);
        EnergyCost.UpgradeBy(-1);
    }
}