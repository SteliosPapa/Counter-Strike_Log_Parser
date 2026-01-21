import type { components } from "../types/backend-api-types";

import Box from "@mui/material/Box";
import Card from "@mui/material/Card";
import CardContent from "@mui/material/CardContent";
import Typography from "@mui/material/Typography";

type Team = components["schemas"]["Team"];

interface MatchOverviewProps {
	mapName: string;
	teamA: Team;
	teamB: Team;
	currentSnapshot: components["schemas"]["GameEvent"];
}

export const MatchOverview = ({
	mapName,
	teamA,
	teamB,
	currentSnapshot,
}: MatchOverviewProps) => {
	const teamAIsCT = currentSnapshot.ctTeamName === teamA.name;
	return (
		<Card elevation={4}>
			<CardContent>
				<Typography variant="h5">Map: {mapName}</Typography>
				<Box
					sx={{
						display: "flex",
						justifyContent: "space-around",
						alignItems: "center",
						mt: 0,
					}}
				>
					<Box textAlign="center">
						<Typography variant="h6">{teamA?.name}</Typography>
						<Typography variant="h4">{currentSnapshot.teamAScore}</Typography>
						<Typography
							variant="caption"
							sx={{ fontWeight: "bold" }}
							color={teamAIsCT ? "primary" : "error"}
						>
							{teamAIsCT ? "CT" : "TERRORIST"}
						</Typography>
					</Box>

					<Box textAlign="center">
						<Typography variant="h4">VS</Typography>
						<Typography variant="body2" color="textSecondary">
							Round: {currentSnapshot.roundNumber}
						</Typography>
					</Box>

					<Box textAlign="center">
						<Typography variant="h6">{teamB?.name}</Typography>
						<Typography variant="h4">{currentSnapshot.teamBScore}</Typography>
						<Typography
							variant="caption"
							sx={{ fontWeight: "bold" }}
							color={!teamAIsCT ? "primary" : "error"}
						>
							{teamAIsCT ? "TERRORIST" : "CT"}
						</Typography>
					</Box>
				</Box>
			</CardContent>
		</Card>
	);
};
