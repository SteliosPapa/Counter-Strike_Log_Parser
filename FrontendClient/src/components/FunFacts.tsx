import React from "react";
import type { components } from "../types/backend-api-types";
import Grid from "@mui/material/Grid";
import Box from "@mui/material/Box";
import FlashlightOnIcon from "@mui/icons-material/FlashlightOn";
import SportsKabaddiIcon from "@mui/icons-material/SportsKabaddi";
import LocalFireDepartmentIcon from "@mui/icons-material/LocalFireDepartment";
import GroupsIcon from "@mui/icons-material/Groups";
import { FunFactCard } from "./FunFactCard";
import { calculateMatchLeaders } from "../helpers/statHelpers";

interface FunFactsProps {
	stats: components["schemas"]["MatchStats"];
}

const FunFacts: React.FC<FunFactsProps> = ({ stats }) => {
	const leaders = calculateMatchLeaders(stats);

	if (!leaders) return null;

	const { topGrenadier, mostBlinded, topDamage, topAssister } = leaders;

	return (
		<Box sx={{ flexGrow: 1, mt: 2, mb: 2 }}>
			<Grid container spacing={3}>
				<Grid size={{ xs: 12, md: 3 }}>
					<FunFactCard
						title="Grenade Launcher"
						playerName={topGrenadier.name}
						icon={<SportsKabaddiIcon />}
						description={
							<>
								Threw <strong>{topGrenadier.grenadesThrown}</strong> grenades
								this match.
							</>
						}
					/>
				</Grid>
				<Grid size={{ xs: 12, md: 3 }}>
					<FunFactCard
						title="The Blind"
						playerName={mostBlinded.name}
						icon={<FlashlightOnIcon />}
						description={
							<>
								Got blinded <strong>{mostBlinded.blindCount}</strong> times.
							</>
						}
					/>
				</Grid>
				<Grid size={{ xs: 12, md: 3 }}>
					<FunFactCard
						title="Nukem"
						playerName={topDamage.name}
						icon={<LocalFireDepartmentIcon />}
						description={
							<>
								Dealt <strong>{topDamage.damageDealt}</strong> total damage.
							</>
						}
					/>
				</Grid>
				<Grid size={{ xs: 12, md: 3 }}>
					<FunFactCard
						title="Playmaker"
						playerName={topAssister.name}
						icon={<GroupsIcon />}
						description={
							<>
								Provided <strong>{topAssister.assists}</strong> assists.
							</>
						}
					/>
				</Grid>
			</Grid>
		</Box>
	);
};

export default FunFacts;