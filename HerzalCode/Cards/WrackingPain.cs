using BaseLib.Extensions;
using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Herzal.HerzalCode.Cards;

public class WrackingPain() : HerzalCard(1,
    CardType.Skill, CardRarity.Rare,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<WitherbloomPower>()];
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<WitherbloomPower>(6)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (cardPlay.Target == null)
            return;
        await PowerCmd.Apply<WitherbloomPower>(choiceContext, cardPlay.Target,
            DynamicVars.Power<WitherbloomPower>().BaseValue,
            Owner.Creature, this);
        await CreatureCmd.Damage(choiceContext, cardPlay.Target, cardPlay.Target.GetPowerAmount<WitherbloomPower>(),
            ValueProp.Unblockable | ValueProp.Unpowered, Owner.Creature, this);
    }
    
    protected override void OnUpgrade()
    {
        DynamicVars.Power<WitherbloomPower>().UpgradeValueBy(2);
    }
}