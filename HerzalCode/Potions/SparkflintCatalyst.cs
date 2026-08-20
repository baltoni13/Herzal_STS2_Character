using BaseLib.Extensions;
using Godot;
using Herzal.HerzalCode.Extensions;
using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace Herzal.HerzalCode.Potions;

public class SparkflintCatalyst: HerzalPotion
{
    public override PotionRarity Rarity => PotionRarity.Uncommon;

    public override PotionUsage Usage => PotionUsage.CombatOnly;

    public override TargetType TargetType => TargetType.AllEnemies;
    
    public override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<WitherbloomPower>()];
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<WitherbloomPower>(10)];
    
    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        foreach (var enemy in Owner.Creature.CombatState!.HittableEnemies)
        {
            var instance = NCombatRoom.Instance;
            NCombatRoom.Instance?.PlaySplashVfx(enemy, Colors.Red);
            await PowerCmd.Apply<WitherbloomPower>(choiceContext, enemy,
                DynamicVars.Power<WitherbloomPower>().BaseValue,
                Owner.Creature, null);
        }
    }
}