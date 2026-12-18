/*using System.Reflection;
using BaseLib.Patches.Utils;
using HarmonyLib;
using Herzal.HerzalCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace Herzal.HerzalCode.Singletons;

public class ClonePostfix
{
    [HarmonyPatch(typeof(CloneRestSiteOption), nameof(CloneRestSiteOption.OnSelect))]
    public class ClonePatch
    {
        public static async Task<bool> Postfix(CloneRestSiteOption cloneRestSiteOption)
        {
            var list = cloneRestSiteOption.Owner.Deck.Cards.Where(c => c is JuggernautUnit).ToList();
            var results = new List<CardPileAddResult>();
            foreach (var mutableCard in list)
            {
                var card = cloneRestSiteOption.Owner.RunState.CloneCard(mutableCard);
                results.Add(await CardPileCmd.Add(card, PileType.Deck));
            }
            CardCmd.PreviewCardPileAdd(results, style: CardPreviewStyle.MessyLayout);
            return true;
        }
    }
}*/