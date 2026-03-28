using BaseLib.Abstracts;
using BaseLib.Extensions;
using Godot;
using TheKnight.TheKnightCode.Extensions;

namespace TheKnight.TheKnightCode.Powers;

public abstract class TheKnightPower : CustomPowerModel {
	//Loads from TheKnight/images/powers/your_power.png
	public override string CustomPackedIconPath {
		get {
			var path = $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
			return ResourceLoader.Exists(path) ? path : "power.png".PowerImagePath();
		}
	}

	public override string CustomBigIconPath {
		get {
			var path = $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();
			return ResourceLoader.Exists(path) ? path : "power.png".BigPowerImagePath();
		}
	}
}