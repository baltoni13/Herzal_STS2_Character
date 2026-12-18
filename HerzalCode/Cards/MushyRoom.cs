using Herzal.HerzalCode.Cards;
using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Herzal.HerzalCode.Cards;

public class MushyRoom() : HerzalCard(1, CardType.Power,
    CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new ("AttackDamageReduction", 3)];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<WitherbloomPower>()];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<MushyRoomPower>(choiceContext, Owner.Creature, DynamicVars["AttackDamageReduction"].BaseValue,
            Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        
        DynamicVars["AttackDamageReduction"].UpgradeValueBy(1);

    }
}