using Herzal.HerzalCode.Enchantments;
using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace Herzal.HerzalCode.Cards;

public class SalvageMachine() : HerzalCard(2,
    CardType.Power, CardRarity.Rare,
    TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [.. HoverTipFactory.FromEnchantment<Speedstone>(), HoverTipFactory.FromCard<ScrapMetal>(IsUpgraded)];
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if(IsUpgraded)
            await PowerCmd.Apply<SalvageMachineUpgradedPower>(choiceContext, Owner.Creature, 1,
                Owner.Creature, this);
        else
            await PowerCmd.Apply<SalvageMachinePower>(choiceContext, Owner.Creature, 1,
                Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
    }
}