import type { components } from "../types/backend-api-types";

import Paper from "@mui/material/Paper";
import Table from "@mui/material/Table";
import TableBody from "@mui/material/TableBody";
import TableCell from "@mui/material/TableCell";
import TableContainer from "@mui/material/TableContainer";
import TableHead from "@mui/material/TableHead";
import TableRow from "@mui/material/TableRow";

type Team = components["schemas"]["Team"];

interface PlayerStatsTableProps {
	snapshot: components["schemas"]["GameEvent"];
}

export const PlayerStatsTable = ({ snapshot }: PlayerStatsTableProps) => {
	const getSide = (teamName: string | null = "") => {
		if (teamName === snapshot.ctTeamName) return "CT";
		if (teamName === snapshot.tTeamName) return "TERRORIST";
		return "Unknown";
	};

	const playersRows = (teamState: Team) =>
		Object.values(teamState.players).map((player) => {
			const playerTeam = getSide(teamState.name);
			return (
				<TableRow key={player.steamId}>
					<TableCell component="th" scope="row">
						{player.name}
					</TableCell>
					<TableCell>{teamState.name}</TableCell>
					<TableCell
						sx={{
							color:
								playerTeam === "CT"
									? "primary.main"
									: playerTeam === "TERRORIST"
										? "error.main"
										: "text.secondary",
							fontWeight: "bold",
						}}
					>
						{playerTeam}
					</TableCell>
					<TableCell align="right">{player.kills}</TableCell>
					<TableCell align="right">{player.assists}</TableCell>
					<TableCell align="right">{player.deaths}</TableCell>
					<TableCell align="right">
						{player.kills > 0
							? Math.round((player.headshots / player.kills) * 100)
							: 0}
						%
					</TableCell>
					<TableCell align="right">{player.damageDealt}</TableCell>
					<TableCell align="right">{player.damageReceived}</TableCell>
				</TableRow>
			);
		});

	return (
		<TableContainer component={Paper} elevation={4}>
			<Table size="small">
				<TableHead>
					<TableRow>
						<TableCell>Player</TableCell>
						<TableCell>Team</TableCell>
						<TableCell>Side</TableCell>
						<TableCell align="right">Kills</TableCell>
						<TableCell align="right">Assists</TableCell>
						<TableCell align="right">Deaths</TableCell>
						<TableCell align="right">Headshots %</TableCell>
						<TableCell align="right">Damage done</TableCell>
						<TableCell align="right">Damage received</TableCell>
					</TableRow>
				</TableHead>
				<TableBody>
					{playersRows(snapshot.teamAState)}
					{playersRows(snapshot.teamBState)}
				</TableBody>
			</Table>
		</TableContainer>
	);
};
