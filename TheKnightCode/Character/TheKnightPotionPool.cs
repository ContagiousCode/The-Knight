using BaseLib.Abstracts;
using Godot;

namespace TheKnight.TheKnightCode.Character;

public class TheKnightPotionPool : CustomPotionPoolModel {
	public override string EnergyColorName => TheKnight.CharacterId;
	public override Color LabOutlineColor => TheKnight.Color;
}