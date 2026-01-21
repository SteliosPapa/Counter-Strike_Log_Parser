import type { components } from "../types/backend-api-types";
import Box from "@mui/material/Box";
import Card from "@mui/material/Card";
import CardContent from "@mui/material/CardContent";
import CardHeader from "@mui/material/CardHeader";
import Typography from "@mui/material/Typography";
import Stack from "@mui/material/Stack";
import Divider from "@mui/material/Divider";

type RoundStats = components["schemas"]["RoundStats"];

interface RoundHistoryProps {
	rounds: RoundStats[];
}

const formatDuration = (seconds: number) => {
	const mins = Math.floor(seconds / 60);
	const secs = Math.floor(seconds % 60);
	return `${mins}:${secs.toString().padStart(2, "0")}`;
};

export const RoundHistory = ({ rounds }: RoundHistoryProps) => {
	return (
		<Card elevation={4}>
			<CardHeader sx={{ pt: 3, pb: 0 }} title="Round History" />
			<CardContent>
				<Box
					sx={{
						display: "flex",
						padding: 2,
						flexWrap: "wrap",
						gap: 2,
					}}
				>
					{rounds.map((round) => {
						const wonByCT = round.winningSide === "CT";
						const winnerName = wonByCT ? round.ctTeam : round.tTeam;
						const statusClass = wonByCT ? "ct-win" : "t-win";

						return (
							<Card
								key={round.roundNumber}
								variant="elevation"
								className={`round-card ${statusClass}`}
							>
								<div className={`round-card-stripe ${statusClass}`} />
								<CardContent
									sx={{
										width: 150,
										p: 1,
										"&:last-child": { pb: 1 },
										textAlign: "center",
									}}
								>
									<Typography
										variant="caption"
										color="textSecondary"
										display="block"
									>
										Round {round.roundNumber}
									</Typography>
									<Typography variant="h6" sx={{ fontWeight: "bold", my: 0.5 }}>
										{round.teamAScore} - {round.teamBScore}
									</Typography>
									<Stack
										direction="row"
										divider={<Divider orientation="vertical" flexItem />}
										spacing={1}
										justifyContent="center"
										alignItems="center"
									>
										<Typography noWrap variant="subtitle2">
											{winnerName}
										</Typography>
										<Typography variant="subtitle2">
											{formatDuration(round.durationSeconds)}
										</Typography>
									</Stack>
								</CardContent>
							</Card>
						);
					})}
				</Box>
			</CardContent>
		</Card>
	);
};
