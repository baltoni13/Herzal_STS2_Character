using BaseLib.Extensions;
using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Herzal.HerzalCode.Cards;

public class Frostpiercer() : HerzalCard(1,
    CardType.Power, CardRarity.Uncommon,
    TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<WitherbloomPower>()];
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<WitherbloomPower>(4)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<FrostpiercerPower>(choiceContext, Owner.Creature, DynamicVars.Power<WitherbloomPower>().BaseValue,
            Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Power<WitherbloomPower>().UpgradeValueBy(2);
    }
}