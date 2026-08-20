using HarmonyLib;
using Herzal.HerzalCode.Enchantments;
using MegaCrit.Sts2.Core.Models;

namespace Herzal.HerzalCode.Singletons;

public class SeekstoneCollectionSingleton
{
    private static Dictionary<int, CardModel>
        SeekstoneList = new();

    public static bool WasAutoPlayedThisTurn(CardModel card)
    {
        return SeekstoneList.ContainsValue(card);
    }

    public static void AddCardToList(CardModel card)
    {
        SeekstoneList.Add(SeekstoneList.Count + 1, card);
    }

    public static Task ClearList()
    {
        SeekstoneList.Clear();
        return Task.CompletedTask;
    }
}