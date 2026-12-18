using HarmonyLib;
using Herzal.HerzalCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models;

namespace Herzal.HerzalCode.Singletons;

public class TitanicSingleton
{
    [HarmonyPatch(typeof(EnchantmentModel), nameof(EnchantmentModel.CanEnchant))]
    public class TitanicPatch
    {
        public static bool Prefix(ref bool __result, CardModel card)
        {
            if (!card.Keywords.Contains(HerzalCardKeyword.Titanic)) return true;
            __result = false;
            return false;
        }
    }
}