using BaseLib.Abstracts;
using BaseLib.Utils;
using TheKnight.TheKnightCode.Character;

namespace TheKnight.TheKnightCode.Potions;

[Pool(typeof(TheKnightPotionPool))]
public abstract class TheKnightPotion : CustomPotionModel;