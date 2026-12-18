using Herzal.HerzalCode.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace Herzal.HerzalCode.Relics;

public class SteelStockpile() : HerzalRelic
{
    private bool _isActivating;
    private int _turnsSeen;
    
    public override RelicRarity Rarity =>
        RelicRarity.Uncommon;
    
    public override bool ShowCounter => true;
    
    public override int DisplayAmount => !IsActivating ? TurnsSeen : DynamicVars["Turns"].IntValue;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<ArmorPower>(10), new("Turns", 3M)];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<ArmorPower>()];
    
    private bool IsActivating
    {
        get => _isActivating;
        set
        {
            AssertMutable();
            _isActivating = value;
            InvokeDisplayAmountChanged();
        }
    }
    
    [SavedProperty]
    public int TurnsSeen
    {
        get => _turnsSeen;
        set
        {
            AssertMutable();
            _turnsSeen = value;
            InvokeDisplayAmountChanged();
        }
    }

    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!participants.Contains(Owner.Creature))
            return;
        TurnsSeen = (TurnsSeen + 1) % DynamicVars["Turns"].IntValue;
        Status = TurnsSeen == DynamicVars["Turns"].IntValue - 1 ? RelicStatus.Active : RelicStatus.Normal;
        if (TurnsSeen != 0)
            return;
        await TaskHelper.RunSafely(DoActivateVisuals());
        await PowerCmd.Apply<ArmorPower>(new ThrowingPlayerChoiceContext(), Owner.Creature,
            DynamicVars["ArmorPower"].IntValue, Owner.Creature, null);
    }
    
    private async Task DoActivateVisuals()
    {
        IsActivating = true;
        Flash();
        await Cmd.Wait(1f);
        IsActivating = false;
    }
    
    public override Task AfterCombatEnd(CombatRoom _)
    {
        Status = RelicStatus.Normal;
        return Task.CompletedTask;
    }
}