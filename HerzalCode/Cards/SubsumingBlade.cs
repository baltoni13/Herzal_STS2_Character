using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Herzal.HerzalCode.Cards;

public class SubsumingBlade() : HerzalCard(1,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.AnyEnemy)
{  
    private decimal ExtraDamageFromSubsumingBladePlays
    {
        get => _extraDamageFromSubsumingBladePlays;
        set
        {
            AssertMutable();
            _extraDamageFromSubsumingBladePlays = value;
        }
    }
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(5, ValueProp.Move), new("Increase", 2)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (cardPlay.Target != null)
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue).WithHitCount(2).FromCard(this, cardPlay)
                .Targeting(cardPlay.Target)
                .WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
        if (Owner.PlayerCombatState != null)
        {
            var blades = Owner.PlayerCombatState.AllCards.OfType<SubsumingBlade>();
            var baseValue = DynamicVars["Increase"].BaseValue;
            foreach (var blade in blades)
                blade.BuffFromSubsumingBladePlay(baseValue);
        }
    }

    protected override void OnUpgrade()
    {
        //DynamicVars.Damage.UpgradeValueBy(1);
        DynamicVars["Increase"].UpgradeValueBy(2);
    }
    
    protected override void AfterDowngraded()
    {
        base.AfterDowngraded();
        var damage = DynamicVars.Damage;
        damage.BaseValue += ExtraDamageFromSubsumingBladePlays;
    }

    private void BuffFromSubsumingBladePlay(Decimal extraDamage)
    {
        var damage = DynamicVars.Damage;
        damage.BaseValue += extraDamage;
        ExtraDamageFromSubsumingBladePlays += extraDamage;
    }
    
    private decimal _extraDamageFromSubsumingBladePlays;
}