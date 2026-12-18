using Herzal.HerzalCode.Cards;
using Herzal.HerzalCode.Enchantments;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Herzal.HerzalCode.Cards;

public class OnehornsTome() : HerzalCard(1,
    CardType.Skill, CardRarity.Rare,
    TargetType.Self)
{ 
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromEnchantment<Frenzystone>();
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var enchantment = ModelDb.Enchantment<Frenzystone>();
        var prefs = new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, (int) DynamicVars.Cards.BaseValue);
        var list = (await CardSelectCmd.FromHand(choiceContext, cardPlay.Card.Owner, prefs, enchantment.CanEnchant, this)).ToList();
        if (list.Count == 0)
            return;
        foreach (var cardModel in list)
            CardCmd.Enchant(enchantment.ToMutable(), cardModel, 1);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}