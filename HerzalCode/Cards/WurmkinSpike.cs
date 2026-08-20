using BaseLib.Extensions;
using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Herzal.HerzalCode.Cards;

public class WurmkinSpike() : HerzalCard(0,
    CardType.Skill, CardRarity.Rare,
    TargetType.AllEnemies)
{
    protected override bool HasEnergyCostX => true;
    
    public override IEnumerable<CardKeyword> CanonicalKeywords => [(CardKeyword.Exhaust)];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<WitherbloomPower>()];
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<WitherbloomPower>(6)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var xValue = ResolveEnergyXValue();
        if (IsUpgraded)
            xValue++;
        for (var i = 0; i < xValue; ++i)
        {
            var combatState = CombatState;
            if (combatState == null) continue;
            foreach (var hittableEnemy in combatState.HittableEnemies)
            {
                await PowerCmd.Apply<WitherbloomPower>(choiceContext, hittableEnemy,
                    DynamicVars.Power<WitherbloomPower>().BaseValue,
                    Owner.Creature, this);
            }
        }
    }
}