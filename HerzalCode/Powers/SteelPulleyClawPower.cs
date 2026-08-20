using Herzal.HerzalCode.Enchantments;
using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace Herzal.HerzalCode.Powers;

public class SteelPulleyClawPower() : HerzalPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromEnchantment<Smidgestone>();

    public override async Task AfterCardDrawnEarly(PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
    {
        var enchantment = ModelDb.Enchantment<Smidgestone>();
        if (enchantment.CanEnchant(card))
        {
            CardCmd.Enchant(enchantment.ToMutable(), card, 1);
            await PowerCmd.ModifyAmount(choiceContext, this, -1, null, null);
        }
        await Task.CompletedTask;
    }
}