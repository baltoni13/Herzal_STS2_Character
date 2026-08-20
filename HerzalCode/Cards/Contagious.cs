using BaseLib.Extensions;
using Herzal.HerzalCode.Cards;
using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Herzal.HerzalCode.Cards;

public class Contagious() : HerzalCard(2,
    CardType.Skill, CardRarity.Rare,
    TargetType.AllEnemies)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Amount", 1)];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<WitherbloomPower>()];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var combatState = CombatState;
        if (combatState != null)
            foreach (var hittableEnemy in combatState.HittableEnemies)
                await PowerCmd.Apply<WitherbloomPower>(choiceContext, hittableEnemy,
                    DynamicVars["Amount"].IntValue * hittableEnemy.GetPowerAmount<WitherbloomPower>(),
                    Owner.Creature, this);
        CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat(CreateClone(), PileType.Discard, Owner), 1f);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Amount"].UpgradeValueBy(1);
    }
}