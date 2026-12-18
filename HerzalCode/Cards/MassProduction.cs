using Herzal.HerzalCode.Enchantments;
using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Herzal.HerzalCode.Cards;

public class MassProduction() : HerzalCard(1,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [ new PowerVar<ArmorPower>(6)];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromEnchantment<Twinstone>();

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await PowerCmd.Apply<ArmorPower>(choiceContext, Owner.Creature,
            DynamicVars["ArmorPower"].IntValue, Owner.Creature, this);
        var enchantment = ModelDb.Enchantment<Twinstone>();
        var prefs = new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, 1);
        var card = (await CardSelectCmd.FromHand(choiceContext, Owner, prefs, enchantment.CanEnchant, this)).FirstOrDefault();
        if (card == null)
            return;
        CardCmd.Enchant(enchantment.ToMutable(), card, 1);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["ArmorPower"].UpgradeValueBy(3);
    }
}