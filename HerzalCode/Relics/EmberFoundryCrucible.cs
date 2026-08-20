using Herzal.HerzalCode.Enchantments;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace Herzal.HerzalCode.Relics;

public class EmberFoundryCrucible() : HerzalRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Rare;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromEnchantment<Emberstone>();
    
    public override async Task BeforeHandDraw(
        Player player,
        PlayerChoiceContext choiceContext,
        ICombatState combatState)
    {
        if (Owner.PlayerCombatState != null && (player != Owner || Owner.PlayerCombatState.TurnNumber != 1))
            return;
        Flash();
        var enchantment = ModelDb.Enchantment<Emberstone>();
        var list = PileType.Draw.GetPile(Owner).Cards
            .Where(c => enchantment.CanEnchant(c) && c.CanonicalKeywords.Contains(CardKeyword.Exhaust)).ToList();
        foreach (var card in list)
            CardCmd.Enchant(enchantment.ToMutable(), card, 1);
        CardCmd.Preview(list);
        await Cmd.CustomScaledWait(0.5f, 1f);
    }
}