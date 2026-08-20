using Herzal.HerzalCode.Enchantments;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Herzal.HerzalCode.Relics;

public class FusedPyreshard() : HerzalRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Rare;

    public override bool HasUponPickupEffect => true;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromEnchantment<PyreHeart>();

    private CardModel _enchantedCard = null!;
    
    private CardModel EnchantedCard
    {
        get => _enchantedCard;
        set
        {
            AssertMutable();
            _enchantedCard = value;
        }
    }
    
    public override async Task AfterObtained()
    {
        var prefs = new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, 1);
        var enchantment = ModelDb.Enchantment<PyreHeart>();
        foreach (var card in await CardSelectCmd.FromDeckForEnchantment(Owner, enchantment, 1, prefs))
        {
            CardCmd.Enchant(enchantment.ToMutable(), card, 1);
            CardCmd.Preview(card);
            EnchantedCard = card;
        }
        enchantment = null;
    }
}