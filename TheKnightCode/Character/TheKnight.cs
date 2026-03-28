using BaseLib.Abstracts;
using TheKnight.TheKnightCode.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using TheKnight.TheKnightCode.Cards.Attacks;
using TheKnight.TheKnightCode.Cards.Skills;

namespace TheKnight.TheKnightCode.Character;




public class TheKnight : PlaceholderCharacterModel {
	public const string CharacterId = "TheKnight";
	
	public static readonly Color Color = new("ffffff");
	public override Color NameColor => Color;
	public override CharacterGender Gender => CharacterGender.Neutral;
	public override int StartingHp => 70;
	
	private static int NailLevel = 1;
	public static int NailDamage = 5;
	public static int MaxSoul = 99;
	public static int CurrentSoul;
	

	public override IEnumerable<CardModel> StartingDeck => [
		ModelDb.Card<StrikeKnight>(),
		ModelDb.Card<StrikeKnight>(),
		ModelDb.Card<StrikeKnight>(),
		ModelDb.Card<StrikeKnight>(),
		ModelDb.Card<StrikeKnight>(),
		ModelDb.Card<DefendKnight>(),
		ModelDb.Card<DefendKnight>(),
		ModelDb.Card<DefendKnight>(),
		ModelDb.Card<DefendKnight>(),
		ModelDb.Card<DefendKnight>()
	];

	public override IReadOnlyList<RelicModel> StartingRelics => [
		ModelDb.Relic<PrismaticGem>()
	];

	public override CardPoolModel CardPool => ModelDb.CardPool<TheKnightCardPool>();
	public override RelicPoolModel RelicPool => ModelDb.RelicPool<TheKnightRelicPool>();
	public override PotionPoolModel PotionPool => ModelDb.PotionPool<TheKnightPotionPool>();

	/*  PlaceholderCharacterModel will utilize placeholder basegame assets for most of your character assets until you
	    override all the other methods that define those assets.
	    These are just some of the simplest assets, given some placeholders to differentiate your character with.
	    You don't have to, but you're suggested to rename these images. */
	public override string CustomIconTexturePath => "character_icon_char_name.png".CharacterUiPath();
	public override string CustomCharacterSelectIconPath => "char_select_char_name.png".CharacterUiPath();
	public override string CustomCharacterSelectLockedIconPath => "char_select_char_name_locked.png".CharacterUiPath();
	public override string CustomMapMarkerPath => "map_marker_char_name.png".CharacterUiPath();
}