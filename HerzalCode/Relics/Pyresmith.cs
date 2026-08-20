using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Herzal.HerzalCode.Relics;

public class Pyresmith() : HerzalRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Starter;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(9, ValueProp.Unpowered)];

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner)
            return;
        var combatState = player.Creature.CombatState;
        if (Owner.PlayerCombatState != null && Owner.PlayerCombatState.TurnNumber != 1)
            return;
        Flash();
        if (combatState != null)
        {
            VfxCmd.PlayOnCreatureCenters(combatState.HittableEnemies, "vfx/vfx_attack_slash");
            await CreatureCmd.Damage(choiceContext, combatState.HittableEnemies, DynamicVars.Damage, Owner.Creature);
        }
    }

}