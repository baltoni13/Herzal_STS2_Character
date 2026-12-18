using Herzal.HerzalCode.Cards;
using Herzal.HerzalCode.Enchantments;
using Herzal.HerzalCode.Powers;
using Herzal.HerzalCode.Singletons;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Herzal.HerzalCode.Cards;

public class BlessingOfTheTitans() : HerzalCard(2,
    CardType.Power, CardRarity.Ancient,
    TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [HerzalCardKeyword.Titanic];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [.. HoverTipFactory.FromEnchantment<DominatingPower>(), ..HoverTipFactory.FromEnchantment<SavageSkin>(), ..HoverTipFactory.FromEnchantment<EntropicEnergy>()];
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<BlessingOfTheTitansPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}