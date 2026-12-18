using Herzal.HerzalCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Herzal.HerzalCode.Cards;

public class Weldling() : HerzalCard(3, CardType.Attack,
    CardRarity.Common, TargetType.AnyEnemy)
{
    public override bool GainsBlock => true;
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(20, ValueProp.Move), new BlockVar("BlockNextTurn", 20, ValueProp.Move)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var dynamicVar = (BlockVar) DynamicVars["BlockNextTurn"];
        var combatState = CombatState;
        if (combatState != null)
        {
            Decimal blockNextTurnAmount = Hook.ModifyBlock(combatState, Owner.Creature, dynamicVar.BaseValue,
                dynamicVar.Props, this, cardPlay, out IEnumerable<AbstractModel> _);
            if (cardPlay.Target != null)
                await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                    .FromCard(this, cardPlay)
                    .Targeting(cardPlay.Target)
                    .WithHitFx("vfx/vfx_attack_slash")
                    .Execute(choiceContext);
            await PowerCmd.Apply<BlockNextTurnPower>(choiceContext, Owner.Creature, blockNextTurnAmount,
                this.Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
        DynamicVars["BlockNextTurn"].UpgradeValueBy(3);
    }
}