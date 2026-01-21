import type { components } from "../types/backend-api-types";

type Player = components["schemas"]["Player"];
type MatchStats = components["schemas"]["MatchStats"];

export interface MatchLeaders {
	topGrenadier: Player;
	mostBlinded: Player;
	topDamage: Player;
	topAssister: Player;
}

export const calculateMatchLeaders = (
	stats: MatchStats
): MatchLeaders | null => {
	const allPlayers = [
		...Object.values(stats.teamA.players),
		...Object.values(stats.teamB.players),
	];

	if (allPlayers.length === 0) return null;

	let topGrenadier = allPlayers[0];
	let mostBlinded = allPlayers[0];
	let topDamage = allPlayers[0];
	let topAssister = allPlayers[0];

	for (let i = 1; i < allPlayers.length; i++) {
		const p = allPlayers[i];
		if (p.grenadesThrown > topGrenadier.grenadesThrown) topGrenadier = p;
		if (p.blindCount > mostBlinded.blindCount) mostBlinded = p;
		if (p.damageDealt > topDamage.damageDealt) topDamage = p;
		if (p.assists > topAssister.assists) topAssister = p;
	}

	return {
		topGrenadier,
		mostBlinded,
		topDamage,
		topAssister,
	};
};
