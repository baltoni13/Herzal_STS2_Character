using BaseLib.Common.Rewards.LinkedRewardSet;
using Herzal.HerzalCode.Enchantments;
using Herzal.HerzalCode.Rewards;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;

namespace Herzal.HerzalCode.Powers;

public class BlessingOfTheTitansPower() : HerzalPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [.. HoverTipFactory.FromEnchantment<DominatingPower>(), ..HoverTipFactory.FromEnchantment<SavageSkin>(), ..HoverTipFactory.FromEnchantment<EntropicEnergy>()];
    
    public override Task AfterCombatEnd(CombatRoom room)
    {
        var enchantmentA = ModelDb.Enchantment<DominatingPower>();
        var enchantmentS = ModelDb.Enchantment<SavageSkin>();
        var enchantmentP = ModelDb.Enchantment<EntropicEnergy>();
        for (int index = 0; index < Amount; ++index)
            if (Owner.Player != null)
            {
                var rewardA = new AncientEnchantmentReward(ModelDb.Enchantment<DominatingPower>().Id, 1, CardType.Attack, AncientEnchantmentReward.EnchantRewardFilter.Attack, Owner.Player);
                var rewardS = new AncientEnchantmentReward(ModelDb.Enchantment<SavageSkin>().Id, 1, CardType.Skill, AncientEnchantmentReward.EnchantRewardFilter.Skill, Owner.Player);
                var rewardP = new AncientEnchantmentReward(ModelDb.Enchantment<EntropicEnergy>().Id, 1, CardType.Power, AncientEnchantmentReward.EnchantRewardFilter.Power, Owner.Player);
                var list = new List<Reward> { rewardA, rewardS, rewardP };
                room.AddExtraReward(Owner.Player, new CustomLinkedRewardSet(list, Owner.Player));
            }
                
        return Task.CompletedTask;
    }
}