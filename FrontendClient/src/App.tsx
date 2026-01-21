import { useEffect, useState } from "react";
import { fetchSampleStats, uploadLogFile } from "./api";
import type { components } from "./types/backend-api-types";
import CloudUploadIcon from "@mui/icons-material/CloudUpload";
import { MatchOverview } from "./components/MatchOverview";
import { TimelineControl } from "./components/TimelineControl";
import { PlayerStatsTable } from "./components/PlayerStatsTable";
import { RoundHistory } from "./components/RoundHistory";
import FunFacts from "./components/FunFacts";

import Alert from "@mui/material/Alert";
import Backdrop from "@mui/material/Backdrop";
import Box from "@mui/material/Box";
import Button from "@mui/material/Button";
import CircularProgress from "@mui/material/CircularProgress";
import Container from "@mui/material/Container";
import Grid from "@mui/material/Grid";
import Typography from "@mui/material/Typography";

function App() {
	const [stats, setStats] = useState<
		components["schemas"]["MatchStats"] | null
	>(null);
	const [currentEventId, setCurrentEventId] = useState<number>(0);
	const [error, setError] = useState<string | null>(null);
	const [loading, setLoading] = useState<boolean>(false);

	const currentSnapshot =
		stats && stats.timeline && stats.timeline[currentEventId];

	useEffect(() => {
		const initData = async () => {
			setLoading(true);
			const { success, data, error } = await fetchSampleStats();
			if (success && data) {
				setStats(data);
				setCurrentEventId(
					data.timeline && data.timeline.length > 0
						? data.timeline.length - 1
						: 0
				);
				setError(null);
			} else {
				setError(
					error || "Unknown error occurred while fetching sample stats."
				);
			}
			setLoading(false);
		};
		initData();
	}, []);

	const handleFileUpload = async (
		event: React.ChangeEvent<HTMLInputElement>
	) => {
		const file = event.target.files?.[0];
		if (!file) return;

		setLoading(true);
		const { success, data, error } = await uploadLogFile(file);
		if (success && data) {
			setStats(data);
			setCurrentEventId(
				data.timeline && data.timeline.length > 0 ? data.timeline.length - 1 : 0
			);
			setError(null);
		} else {
			setError(error || "Unknown error occurred during upload.");
		}
		setLoading(false);
		event.target.value = "";
	};

	const maxEventId =
		stats && stats.timeline && stats.timeline.length > 0
			? stats.timeline.length - 1
			: 0;

	return (
		<Container maxWidth="lg" sx={{ mt: 4, mb: 4, position: "relative" }}>
			<Backdrop
				sx={{ color: "#fff", zIndex: (theme) => theme.zIndex.drawer + 1 }}
				open={loading}
			>
				<CircularProgress color="inherit" />
			</Backdrop>

			<Typography variant="h3" gutterBottom align="center">
				CS Match Statistics
			</Typography>

			<Box sx={{ display: "flex", justifyContent: "center", mb: 4 }}>
				<Button
					component="label"
					variant="contained"
					disabled={loading}
					startIcon={<CloudUploadIcon />}
				>
					{loading ? "Processing..." : "Upload Log File"}
					<input
						type="file"
						hidden
						onChange={handleFileUpload}
						disabled={loading}
					/>
				</Button>
			</Box>

			{error && (
				<Alert severity="error" sx={{ mb: 3 }}>
					{error}
				</Alert>
			)}

			{stats && currentSnapshot && !loading && !error && (
				<Grid container spacing={3}>
					<Grid size={{ xs: 12 }}>
						<TimelineControl
							currentEventId={currentEventId}
							maxEventId={maxEventId}
							onEventChange={setCurrentEventId}
							currentEventDescription={currentSnapshot.description}
						/>
					</Grid>
					<Grid size={{ xs: 12 }}>
						<MatchOverview
							mapName={stats.mapName}
							teamA={stats.teamA}
							teamB={stats.teamB}
							currentSnapshot={currentSnapshot}
						/>
					</Grid>
					<Grid size={{ xs: 12 }}>
						<PlayerStatsTable snapshot={currentSnapshot} />
					</Grid>
					<Grid size={{ xs: 12 }}>
						<RoundHistory rounds={stats.rounds} />
					</Grid>
					<Grid size={{ xs: 12 }}>
						<FunFacts stats={stats} />
					</Grid>
				</Grid>
			)}
		</Container>
	);
}

export default App;
