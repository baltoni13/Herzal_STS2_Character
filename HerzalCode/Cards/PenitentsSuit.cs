using Herzal.HerzalCode.Enchantments;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Herzal.HerzalCode.Cards;

public class PenitentsSuit() : HerzalCard(1,
    CardType.Skill, CardRarity.Common,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(3)];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [EnergyHoverTip, .. HoverTipFactory.FromEnchantment<AsceticPenance>()];
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, Owner);
        var enchantment = ModelDb.Enchantment<AsceticPenance>();
        if (IsUpgraded)
        {
            var prefs = new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, 1);
            var card = (await CardSelectCmd.FromHand(choiceContext, Owner, prefs, enchantment.CanEnchant, this)).FirstOrDefault();
            if (card == null)
                return;
            CardCmd.Enchant(enchantment.ToMutable(), card, 1);
        }
        else
        {
            var card = Owner.RunState.Rng.CombatCardSelection.NextItem(PileType.Hand.GetPile(Owner).Cards.Where(enchantment.CanEnchant));
            if (card == null)
                return;
            CardCmd.Enchant(enchantment.ToMutable(), card, 1);
        }
    }

    protected override void OnUpgrade()
    {
    }
}