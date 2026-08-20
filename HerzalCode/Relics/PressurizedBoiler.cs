using Herzal.HerzalCode.Relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Herzal.HerzalCode.Relics;

public class PressurizedBoiler() : HerzalRelic
{
    private const string _turnsKey = "Turns";
    
    public override RelicRarity Rarity =>
        RelicRarity.Starter;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(9, ValueProp.Unpowered), new DynamicVar("Turns", 3)];

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner)
            return;
        var combatState = player.Creature.CombatState;
        if (Owner.PlayerCombatState != null && Owner.PlayerCombatState.TurnNumber > DynamicVars["Turns"].BaseValue)
            return;
        Flash();
        if (combatState != null)
        {
            VfxCmd.PlayOnCreatureCenters(combatState.HittableEnemies, "vfx/vfx_attack_slash");
            await CreatureCmd.Damage(choiceContext, combatState.HittableEnemies, DynamicVars.Damage, Owner.Creature);
        }
    }
}