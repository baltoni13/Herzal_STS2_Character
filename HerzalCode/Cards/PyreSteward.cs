using Herzal.HerzalCode.Enchantments;
using Herzal.HerzalCode.Singletons;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Herzal.HerzalCode.Cards;

public class PyreSteward() : HerzalCard(2,
    CardType.Attack, CardRarity.Rare,
    TargetType.AnyEnemy)
{
    public override bool CanBeGeneratedInCombat => false;
    
    protected override HashSet<CardTag> CanonicalTags => 
    [
        (CardTag)HerzalCardTag.Steward
    ];
    
    public override IEnumerable<CardKeyword> CanonicalKeywords => [(CardKeyword.Exhaust)];
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(10, ValueProp.Move)];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.Static(StaticHoverTip.Fatal), .. HoverTipFactory.FromEnchantment<Holystone>()
    ];
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var enchantment = ModelDb.Enchantment<Holystone>();
        var shouldTriggerFatal =
            cardPlay.Target != null && cardPlay.Target.Powers.All(p => p.ShouldOwnerDeathTriggerFatal());
        if (cardPlay.Target != null)
        {
            var attackCommand = await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
                .WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
            if (!shouldTriggerFatal || !attackCommand.Results.SelectMany(r => r).Any((Func<DamageResult, bool>) (r => r.WasTargetKilled)))
                return;
            var card = Owner.RunState.Rng.CombatCardSelection.NextItem(PileType.Deck.GetPile(Owner).Cards.Where(enchantment.CanEnchant));
            if (card != null)
            {
                CardCmd.Enchant<Holystone>(card, 1);
                CardCmd.Preview(card);
            }
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
    }
}