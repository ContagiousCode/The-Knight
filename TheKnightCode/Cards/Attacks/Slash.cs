using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using TheKnight.TheKnightCode.Character;

namespace TheKnight.TheKnightCode.Cards.Attacks;

[Pool(typeof(TheKnightCardPool))]
public class Slash() : TheKnightCard(1, 0, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy) {
	protected override HashSet<CardTag> CanonicalTags => [CardTag.None];
	protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(5,ValueProp.Move)];
	

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play) {
		await CommonActions.CardAttack(this, play.Target).Execute(choiceContext);
	}

	protected override void OnUpgrade() {
		DynamicVars.Damage.UpgradeValueBy(4m);
	}
}