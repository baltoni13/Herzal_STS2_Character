using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;

namespace Herzal.HerzalCode.Singletons;

public class CheckForEnchantments
{
    public static bool PlayerOwnsEnchantment<T>(Player player) where T: EnchantmentModel
    {
       return player.PlayerCombatState != null &&
            player.PlayerCombatState.AllCards.Any(c => c.Enchantment is T);
    }

    public static int MaxEnchantmentAmount<T>(Player player) where T: EnchantmentModel
    {
        var max = 0;
        if (player.PlayerCombatState == null) return max;
        var list = player.PlayerCombatState.AllCards.Where(c => c.Enchantment is T).ToList();
        foreach(var card in list)
            if (card.Enchantment != null && card.Enchantment.Amount > max)
                max = card.Enchantment.Amount;
        return max;
    }
}