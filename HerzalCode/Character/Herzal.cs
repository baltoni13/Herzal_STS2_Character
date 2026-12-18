using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using Herzal.HerzalCode.Extensions;
using Godot;
using Herzal.HerzalCode.Cards;
using Herzal.HerzalCode.Relics;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;

namespace Herzal.HerzalCode.Character;

public class Herzal : PlaceholderCharacterModel
{
    public const string CharacterId = "Herzal";

    public static readonly Color Colour = new("c4af9b");

    public override Color NameColor => Colour;
    public override CharacterGender Gender => CharacterGender.Masculine;
    public override int StartingHp => 70;

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<StrikeHerzal>(),
        ModelDb.Card<StrikeHerzal>(),
        ModelDb.Card<StrikeHerzal>(),
        ModelDb.Card<StrikeHerzal>(),
        ModelDb.Card<DefendHerzal>(),
        ModelDb.Card<DefendHerzal>(),
        ModelDb.Card<DefendHerzal>(),
        ModelDb.Card<DefendHerzal>(),
        ModelDb.Card<Smith>(),
        ModelDb.Card<TrainSteward>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<Pyresmith>()
    ];

    public override CardPoolModel CardPool => ModelDb.CardPool<HerzalCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<HerzalRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<HerzalPotionPool>();

    /*  PlaceholderCharacterModel will utilize placeholder basegame assets for most of your character assets until you
        override all the other methods that define those assets.
        These are just some of the simplest assets, given some placeholders to differentiate your character with.
        You don't have to, but you're suggested to rename these images. */
    public override Control CustomIcon
    {
        get
        {
            var icon = NodeFactory<Control>.CreateFromResource(CustomIconTexturePath);
            icon.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            return icon;
        }
    }

    public override string CustomIconTexturePath => "character_icon_Herzal.png".CharacterUiPath();
    public override string CustomCharacterSelectIconPath => "char_select_Herzal.png".CharacterUiPath();
    public override string CustomCharacterSelectLockedIconPath => "char_select_Herzal_locked.png".CharacterUiPath();
    public override string CustomMapMarkerPath => "map_marker_Herzal.png".CharacterUiPath();
    

    //public override string CustomCharacterSelectBg => "select_bg_Herzal.tscn".CharacterUiPath();
}