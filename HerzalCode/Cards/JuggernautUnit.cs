using Herzal.HerzalCode.Enchantments;
using Herzal.HerzalCode.Powers;
using Herzal.HerzalCode.Singletons;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;

namespace Herzal.HerzalCode.Cards;

//Clone interaction missing, too lazy to do it yet.
public sealed class JuggernautUnit() : HerzalCard(2,
    CardType.Attack, CardRarity.Rare,
    TargetType.AnyEnemy)
{
    private int _currentDamage = 25;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [HerzalCardKeyword.Titanic];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(CurrentDamage, ValueProp.Move), new("Spellchain", 0)];

    [SavedProperty]
    private int CurrentDamage
    {
        get => _currentDamage;
        set
        {
            AssertMutable();
            _currentDamage = value;
            DynamicVars.Damage.BaseValue = _currentDamage;
        }
    }

    private bool HolystoneTriggered { get; set; }
    
    private bool SmidgestoneTriggeredThisTurn { get; set; }
    
    private bool EternalstoneTriggered { get; set; }
    
    private bool SwiftTriggered { get; set; }
    
    private bool SownTriggered { get; set; }
    
    private bool VigorousTriggered { get; set; }
    
    private int MomentumDamage { get; set; }

    private int BurststonePlayCount { get; set; } = 1;
    
    private int GlamPlayCount { get; set; } = 1;
    
    private int SpiralPlayCount { get; set; } = 1;

    private int FrenzystonePlayCount { get; set; } = 1;

    public override Task AfterCardDrawn(PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
    {
        if (card != this)
            return Task.CompletedTask;
        
        if (CheckForEnchantments.PlayerOwnsEnchantment<Slither>(Owner) && Pile is { Type: PileType.Hand })
        { 
            EnergyCost.SetThisCombat(NextEnergyCost());
            NCard.FindOnTable(card)?.PlayRandomizeCostAnim();
        }
        
        if (PileType.Hand.GetPile(card.Owner).Cards.Count <= 9 && !SmidgestoneTriggeredThisTurn && CheckForEnchantments.PlayerOwnsEnchantment<Smidgestone>(Owner))
            CardPileCmd.Draw(choiceContext, 1, card.Owner);
        SmidgestoneTriggeredThisTurn = true;
        return Task.CompletedTask;
    }
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        AttackCommand? attackCommand = null;
        if (cardPlay.Target != null)
        {
            attackCommand = await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay)
                .Targeting(cardPlay.Target)
                .WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
        }

        if (CheckForEnchantments.PlayerOwnsEnchantment<Emberstone>(Owner))
            await PlayerCmd.GainEnergy(1, cardPlay.Card.Owner);
        
        if (CheckForEnchantments.PlayerOwnsEnchantment<Sown>(Owner) && !SownTriggered )
        {
            await PlayerCmd.GainEnergy(1, cardPlay.Card.Owner);
            SownTriggered = true;
        }

        if(CheckForEnchantments.PlayerOwnsEnchantment<Adroit>(Owner))
            await CreatureCmd.GainBlock(cardPlay.Card.Owner.Creature, new BlockVar(CheckForEnchantments.MaxEnchantmentAmount<Adroit>(Owner), ValueProp.Move), cardPlay);
            
        
        if (CheckForEnchantments.PlayerOwnsEnchantment<Holystone>(Owner) && !HolystoneTriggered)
        {
            await CreatureCmd.Heal(cardPlay.Card.Owner.Creature, 2);
            HolystoneTriggered = true;
        }

        if (CheckForEnchantments.PlayerOwnsEnchantment<Powerstone>(Owner))
        {
            var target =
                cardPlay.Card.Owner.RunState.Rng.CombatTargets.NextItem(cardPlay.Card.Owner.Creature.CombatState
                    ?.HittableEnemies ?? Array.Empty<Creature>());
            if (target != null)
                await CreatureCmd.Damage(choiceContext, target, new DamageVar(5, ValueProp.Move),
                    cardPlay.Card.Owner.Creature);
        }

        if (CheckForEnchantments.PlayerOwnsEnchantment<PyreHeart>(Owner))
        {
            var shouldTriggerFatal =
                cardPlay.Target != null && cardPlay.Target.Powers.All(p => p.ShouldOwnerDeathTriggerFatal());
            if (attackCommand != null && shouldTriggerFatal && attackCommand.Results.SelectMany(r => r)
                    .Any((Func<DamageResult, bool>)(r => r.WasTargetKilled)))
                CurrentDamage += 2;
        }

        if (CheckForEnchantments.PlayerOwnsEnchantment<Inky>(Owner))
            if (cardPlay.Target != null)
                await PowerCmd.Apply<WeakPower>(choiceContext, cardPlay.Target, 1, cardPlay.Card.Owner.Creature,
                    cardPlay.Card);

        if (CheckForEnchantments.PlayerOwnsEnchantment<DominatingPower>(Owner))
            if (cardPlay.Card.CombatState != null)
                foreach (var enemy in cardPlay.Card.CombatState.HittableEnemies)
                    await PowerCmd.Apply<WitherbloomPower>(choiceContext, enemy, 3, cardPlay.Card.Owner.Creature, this);

        if(CheckForEnchantments.PlayerOwnsEnchantment<SavageSkin>(Owner))
            await PowerCmd.Apply<ArmorPower>(choiceContext, cardPlay.Card.Owner.Creature,
                4, cardPlay.Card.Owner.Creature, this);

        if (CheckForEnchantments.PlayerOwnsEnchantment<Seekstone>(Owner))
        {
                var list = PileType.Hand.GetPile(cardPlay.Card.Owner).Cards.Where(c => c.Enchantment is Seekstone || (c is JuggernautUnit && CheckForEnchantments.PlayerOwnsEnchantment<Seekstone>(cardPlay.Card.Owner))).ToList();
                foreach (var card in list)
                {
                    if (SeekstoneCollectionSingleton.WasAutoPlayedThisTurn(card))
                        continue;
                    SeekstoneCollectionSingleton.AddCardToList(card);
                    await CardCmd.AutoPlay(choiceContext, card, null);
                }
        
                if (!SeekstoneCollectionSingleton.WasAutoPlayedThisTurn(this))
                    await SeekstoneCollectionSingleton.ClearList();
        }

        if (CheckForEnchantments.PlayerOwnsEnchantment<Twinstone>(Owner) && DynamicVars["Spellchain"].BaseValue == 0)
        {
            var clone = CreateClone();
            CardCmd.ApplyKeyword(clone, CardKeyword.Ethereal);
            CardCmd.ApplyKeyword(clone, CardKeyword.Exhaust);
            clone.DynamicVars["Spellchain"].BaseValue = 1;
            await CardPileCmd.AddGeneratedCardToCombat(clone, PileType.Hand, cardPlay.Card.Owner);
        }
        
        if (CheckForEnchantments.PlayerOwnsEnchantment<Speedstone>(Owner))
            await CardPileCmd.Draw(choiceContext, 2, cardPlay.Card.Owner);
        
        if (CheckForEnchantments.PlayerOwnsEnchantment<Swift>(Owner) && !SwiftTriggered )
        {
            await CardPileCmd.Draw(choiceContext,
                CheckForEnchantments.MaxEnchantmentAmount<Swift>(Owner), cardPlay.Card.Owner);
            SwiftTriggered = true;
        }

        if (CheckForEnchantments.PlayerOwnsEnchantment<Vigorous>(Owner))
            VigorousTriggered = true;
            
        if (CheckForEnchantments.PlayerOwnsEnchantment<Momentum>(Owner))
            MomentumDamage += CheckForEnchantments.MaxEnchantmentAmount<Momentum>(Owner);
            
        if (CheckForEnchantments.PlayerOwnsEnchantment<Corrupted>(Owner))
            await CreatureCmd.Damage(choiceContext, cardPlay.Card.Owner.Creature, 2, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, cardPlay.Card, cardPlay);
        
        if (CheckForEnchantments.PlayerOwnsEnchantment<Burststone>(Owner) && BurststonePlayCount != 0)
        {
            BurststonePlayCount = 0;
            await CardCmd.AutoPlay(choiceContext, this, null);
        }
        
        if (CheckForEnchantments.PlayerOwnsEnchantment<Frenzystone>(Owner) && FrenzystonePlayCount != 0)
        {
            BurststonePlayCount = 0;
            await CardCmd.AutoPlay(choiceContext, this, null);
            if (cardPlay.Card.CombatState != null)
            {
                var list = cardPlay.Card.CombatState.GetTeammatesOf(cardPlay.Card.Owner.Creature).Where(c =>
                    c is { IsAlive: true, IsPlayer: true } && c.Player != cardPlay.Card.Owner &&
                    DiscardPileHasCardsToEnchant(c.Player)).ToList();
                if (list.Count != 0)
                {
                    var player = cardPlay.Card.Owner.RunState.Rng.CombatTargets.NextItem(list)?.Player;
                    var enchantment = ModelDb.Enchantment<Frenzystone>();
                    if (player != null)
                    {
                        var card = cardPlay.Card.Owner.RunState.Rng.CombatCardSelection.NextItem(PileType.Discard
                            .GetPile(player).Cards
                            .Where(enchantment.CanEnchant).ToList());
                        if (card != null)
                        {
                            CardCmd.Enchant<Frenzystone>(card, 1);
                            CardCmd.Preview(card);
                        }
                    }
                }
            }
        }

        if (CheckForEnchantments.PlayerOwnsEnchantment<Glam>(Owner) && GlamPlayCount != 0)
        { 
            GlamPlayCount = 0;
            await CardCmd.AutoPlay(choiceContext, this, null);
        }

        if (CheckForEnchantments.PlayerOwnsEnchantment<Spiral>(Owner) && SpiralPlayCount != 0)
        {
            SpiralPlayCount = 0;
            await CardCmd.AutoPlay(choiceContext, this, null);
        }

        BurststonePlayCount = 1;
        SpiralPlayCount = 1;
        
        if (CheckForEnchantments.PlayerOwnsEnchantment<Keepstone>(Owner))
            await CardPileCmd.Add(this, PileType.Draw, CardPilePosition.Top);
    }
    
    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        decimal baseAdd = 0;

        if (cardSource != this)
            return baseAdd;
        
        if (CheckForEnchantments.PlayerOwnsEnchantment<Momentum>(Owner))
            baseAdd += MomentumDamage;
        
        if (CheckForEnchantments.PlayerOwnsEnchantment<Sharp>(Owner))
            baseAdd += CheckForEnchantments.MaxEnchantmentAmount<Sharp>(Owner);
        
        if(CheckForEnchantments.PlayerOwnsEnchantment<Vigorous>(Owner) && !VigorousTriggered)
            baseAdd += CheckForEnchantments.MaxEnchantmentAmount<Vigorous>(Owner);

        if (CheckForEnchantments.PlayerOwnsEnchantment<TezcatarasEmber>(Owner))
            baseAdd += 3;
        
        return baseAdd;
    }

    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer,
        CardModel? cardSource, CardPlay? cardPlay)
    {
        decimal baseMult = 1;

        if (cardSource != this)
            return baseMult;

        if (CheckForEnchantments.PlayerOwnsEnchantment<Corrupted>(Owner))
            baseMult *= 1.5M;
        
        if (CheckForEnchantments.PlayerOwnsEnchantment<Instinct>(Owner))
            baseMult *= 2;

        return baseMult;
    }
    
    public override decimal ModifyBlockAdditive(Creature target, decimal amount, ValueProp props, CardModel? cardModel, CardPlay? play)
    {
        decimal baseAdd = 0;

        if (cardModel != this)
            return baseAdd;
        
        if (CheckForEnchantments.PlayerOwnsEnchantment<Nimble>(Owner))
            baseAdd += CheckForEnchantments.MaxEnchantmentAmount<Nimble>(Owner);
        
        return baseAdd;
    }
    
    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        if (card != this)
        {
            modifiedCost = originalCost;
            return false;
        }
        
        modifiedCost = originalCost;
        
        if (CheckForEnchantments.PlayerOwnsEnchantment<AsceticPenance>(Owner))
            modifiedCost += 2;
        
        if (CheckForEnchantments.PlayerOwnsEnchantment<EntropicEnergy>(Owner))
            modifiedCost -= 1;
        
        if (CheckForEnchantments.PlayerOwnsEnchantment<Smolderstone>(Owner))
            modifiedCost -= 2;
        
        if(CheckForEnchantments.PlayerOwnsEnchantment<TezcatarasEmber>(Owner))
            modifiedCost = 0;
        
        return true;
    }

    public override Task BeforeFlush(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner)
            return Task.CompletedTask;
        if (CheckForEnchantments.PlayerOwnsEnchantment<Freezestone>(Owner) ||
            CheckForEnchantments.PlayerOwnsEnchantment<Steady>(Owner) ||
            CheckForEnchantments.PlayerOwnsEnchantment<RoyallyApproved>(Owner))
            CardCmd.ApplySingleTurnRetain(this);
        return Task.CompletedTask;
    }

    public override Task AfterFlush(
        PlayerChoiceContext choiceContext,
        Player player,
        IReadOnlyCollection<CardModel> flushedCards,
        IReadOnlyCollection<CardModel> retainedCards)
    {
        if (player != Owner)
            return Task.CompletedTask;
        if (CheckForEnchantments.PlayerOwnsEnchantment<Freezestone>(Owner))
            EnergyCost.AddUntilPlayed(-1);
        return Task.CompletedTask;
    }
    
    public override Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if(side != CombatSide.Player)
            return Task.CompletedTask;
        SmidgestoneTriggeredThisTurn = false;
        return Task.CompletedTask;
    }
    
    public override CardLocation ModifyCardPlayResultLocation(
        CardModel card,
        bool isAutoPlay,
        ResourceInfo resources,
        CardLocation location)
    {
        var originalLocation = location;
        
        if (card != this)
            return location;
        
        if(CheckForEnchantments.PlayerOwnsEnchantment<Smolderstone>(Owner) || CheckForEnchantments.PlayerOwnsEnchantment<Goopy>(Owner))
            location.pileType = PileType.Exhaust;

        if (CheckForEnchantments.PlayerOwnsEnchantment<SoulsPower>(Owner))
            location = originalLocation;
        
        if (CheckForEnchantments.PlayerOwnsEnchantment<Eternalstone>(Owner) &&
            location.pileType == PileType.Exhaust && !EternalstoneTriggered)
        {
            location = originalLocation;
            EternalstoneTriggered = true;
        }
        return location;
    }

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (Owner.PlayerCombatState != null && (side != CombatSide.Player || Owner.PlayerCombatState.TurnNumber != 1))
            return Task.CompletedTask;
        
        if(CheckForEnchantments.PlayerOwnsEnchantment<RoyallyApproved>(Owner))
            CardPileCmd.Add(this, PileType.Draw, CardPilePosition.Top);
        
        if(CheckForEnchantments.PlayerOwnsEnchantment<Imbued>(Owner))
            CardPileCmd.Add(this, PileType.Draw, CardPilePosition.Bottom);
        
        return Task.CompletedTask;
    }

    public override async Task AfterAutoPrePlayPhaseEntered(
        PlayerChoiceContext choiceContext,
        Player player)
    {
        if (player.PlayerCombatState != null && (player != Owner || player.PlayerCombatState.TurnNumber > 1 || !CheckForEnchantments.PlayerOwnsEnchantment<Imbued>(Owner)))
            return;
        await CardCmd.AutoPlay(choiceContext, this, null);
    }
    
    public override void ModifyShuffleOrder(
        Player player,
        List<CardModel> cards,
        bool isInitialShuffle)
    {
        if (isInitialShuffle || !cards.Contains(this) || !CheckForEnchantments.PlayerOwnsEnchantment<PerfectFit>(Owner))
            return;
        cards.Remove(this);
        cards.Insert(0, this);
    }
    
    private int NextEnergyCost()
    {
        return TestEnergyCostOverride >= 0 ? TestEnergyCostOverride : Owner.RunState.Rng.CombatEnergyCosts.NextInt(4);
    }

    public int TestEnergyCostOverride { get; set; }

    private static bool DiscardPileHasCardsToEnchant(Player? player)
    {
        var enchantment = ModelDb.Enchantment<Frenzystone>();
        if (player == null) return false;
        var list = PileType.Discard.GetPile(player).Cards.Where(enchantment.CanEnchant).ToList();
        return list.Count != 0;
    }
    
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(5);
    }
}