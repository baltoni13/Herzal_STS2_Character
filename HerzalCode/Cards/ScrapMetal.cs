using BaseLib.Extensions;
using BaseLib.Utils;
using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace Herzal.HerzalCode.Cards;

[Pool(typeof(TokenCardPool))]
public class ScrapMetal() : HerzalCard(0,
    CardType.Skill, CardRarity.Token,
    TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [(CardKeyword.Exhaust)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [EnergyHoverTip, HoverTipFactory.FromPower<ArmorPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<ArmorPower>(3)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<ArmorPower>(choiceContext, Owner.Creature,
            DynamicVars["ArmorPower"].IntValue, Owner.Creature, this);
    }

    public static IEnumerable<ScrapMetal> Create(Player owner, int amount, ICombatState combatState)
    {
        List<ScrapMetal> scrapList = new List<ScrapMetal>();
        for (int index = 0; index < amount; ++index)
            scrapList.Add(combatState.CreateCard<ScrapMetal>(owner));
        return scrapList;
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Power<ArmorPower>().UpgradeValueBy(2);
    }
}