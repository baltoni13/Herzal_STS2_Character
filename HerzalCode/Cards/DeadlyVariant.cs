using BaseLib.Extensions;
using Herzal.HerzalCode.Cards;
using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Herzal.HerzalCode.Cards;

public class DeadlyVariant() : HerzalCard(1,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<WitherbloomPower>(7)];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(CardKeyword.Exhaust)];

    //protected override bool ShouldGlowGoldInternal => Enchantment != null;
    protected override bool ShouldGlowGoldInternal => WasCardExhaustedThisTurn;
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (cardPlay.Target == null)
            return;
        await PowerCmd.Apply<WitherbloomPower>(choiceContext, cardPlay.Target, DynamicVars.Power<WitherbloomPower>().BaseValue,
                Owner.Creature, this);
        //if(cardPlay.Card.Enchantment != null)
        if(WasCardExhaustedThisTurn)
            await PowerCmd.Apply<WitherbloomPower>(choiceContext, cardPlay.Target, DynamicVars.Power<WitherbloomPower>().BaseValue,
                Owner.Creature, this);
    }

    private bool WasCardExhaustedThisTurn
    {
        get
        {
            return CombatManager.Instance.History.Entries.OfType<CardExhaustedEntry>().Any((Func<CardExhaustedEntry, bool>) (e => e.HappenedThisTurn(CombatState) && e.Actor == Owner.Creature));
        }
    }
    
    protected override void OnUpgrade()
    {
        DynamicVars.Power<WitherbloomPower>().UpgradeValueBy(2);
    }
}