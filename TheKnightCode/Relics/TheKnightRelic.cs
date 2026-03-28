using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Godot;
using TheKnight.TheKnightCode.Character;
using TheKnight.TheKnightCode.Extensions;

namespace TheKnight.TheKnightCode.Relics;

[Pool(typeof(TheKnightRelicPool))]
public abstract class TheKnightRelic : CustomRelicModel {
	public override string PackedIconPath {
		get {
			var path = $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".RelicImagePath();
			return ResourceLoader.Exists(path) ? path : "relic.png".RelicImagePath();
		}
	}

	protected override string PackedIconOutlinePath {
		get {
			var path = $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_outline.png".RelicImagePath();
			return ResourceLoader.Exists(path) ? path : "relic_outline.png".RelicImagePath();
		}
	}

	protected override string BigIconPath {
		get {
			var path = $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigRelicImagePath();
			return ResourceLoader.Exists(path) ? path : "relic.png".BigRelicImagePath();
		}
	}
}