using BaseLib.Abstracts;
using Godot;

namespace TheKnight.TheKnightCode.Character;

public class TheKnightRelicPool : CustomRelicPoolModel {
	public override string EnergyColorName => TheKnight.CharacterId;
	public override Color LabOutlineColor => TheKnight.Color;
}