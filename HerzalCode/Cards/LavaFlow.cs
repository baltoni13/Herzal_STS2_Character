using BaseLib.Extensions;
using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Herzal.HerzalCode.Cards;

public class LavaFlow() : HerzalCard(2, CardType.Skill,
    CardRarity.Uncommon, TargetType.AllEnemies)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [(CardKeyword.Exhaust)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<WitherbloomPower>(), HoverTipFactory.FromPower<VulnerablePower>()
    ];
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<WitherbloomPower>(4), new PowerVar<VulnerablePower>(2)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var combatState = CombatState;
        if (combatState != null)
            foreach (var hittableEnemy in combatState.HittableEnemies)
            {
                
                await PowerCmd.Apply<WitherbloomPower>(choiceContext, hittableEnemy,
                    DynamicVars.Power<WitherbloomPower>().BaseValue,
                    Owner.Creature, this);
                await PowerCmd.Apply<VulnerablePower>(choiceContext, hittableEnemy, DynamicVars.Vulnerable.BaseValue,
                    Owner.Creature, this);
            }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Power<WitherbloomPower>().UpgradeValueBy(2);
        //DynamicVars.Power<VulnerablePower>().UpgradeValueBy(1);
    }
}