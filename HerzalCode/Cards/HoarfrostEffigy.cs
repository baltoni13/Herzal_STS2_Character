using BaseLib.Extensions;
using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Herzal.HerzalCode.Cards;

public class HoarfrostEffigy() : HerzalCard(2,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.AnyEnemy)
{
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<WitherbloomPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<WitherbloomPower>(3)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (cardPlay.Target != null)
            await PowerCmd.Apply<WitherbloomPower>(choiceContext, cardPlay.Target,
                DynamicVars.Power<WitherbloomPower>().BaseValue, Owner.Creature, this);
        if (CombatState != null)
            foreach (var creature in CombatState.GetTeammatesOf(Owner.Creature)
                         .Where(c => c is { IsAlive: true, IsPlayer: true } && c != Owner.Creature))
                await PowerCmd.Apply<HoarfrostEffigyPower>(choiceContext, creature, 1, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}