import FirstPageIcon from "@mui/icons-material/FirstPage";
import LastPageIcon from "@mui/icons-material/LastPage";
import NavigateBeforeIcon from "@mui/icons-material/NavigateBefore";
import NavigateNextIcon from "@mui/icons-material/NavigateNext";

import Paper from "@mui/material/Paper";
import Box from "@mui/material/Box";
import IconButton from "@mui/material/IconButton";
import Slider from "@mui/material/Slider";
import Typography from "@mui/material/Typography";

interface TimelineControlProps {
	currentEventId: number;
	maxEventId: number;
	onEventChange: (id: number) => void;
	currentEventDescription: string;
}

export const TimelineControl = ({
	currentEventId,
	maxEventId,
	onEventChange,
	currentEventDescription,
}: TimelineControlProps) => {
	return (
		<Paper sx={{ px: 4, py: 1 }} elevation={4}>
			<Typography sx={{ pt: 2 }} variant="h5">
				Game Timeline
			</Typography>

			<Box
				sx={{
					display: "flex",
					justifyContent: "center",
					alignItems: "center",
					gap: 2,
				}}
			>
				<IconButton
					onClick={() => onEventChange(0)}
					disabled={currentEventId === 0}
					aria-label="jump to start"
				>
					<FirstPageIcon />
				</IconButton>
				<IconButton
					onClick={() => onEventChange(Math.max(0, currentEventId - 1))}
					disabled={currentEventId === 0}
					aria-label="previous event"
				>
					<NavigateBeforeIcon />
				</IconButton>

				<IconButton
					onClick={() =>
						onEventChange(Math.min(maxEventId, currentEventId + 1))
					}
					disabled={currentEventId === maxEventId}
					aria-label="next event"
				>
					<NavigateNextIcon />
				</IconButton>
				<IconButton
					onClick={() => onEventChange(maxEventId)}
					disabled={currentEventId === maxEventId}
					aria-label="jump to end"
				>
					<LastPageIcon />
				</IconButton>
			</Box>
			<Slider
				value={currentEventId}
				min={0}
				max={maxEventId}
				step={1}
				onChange={(_, val) => onEventChange(val)}
				valueLabelDisplay="on"
			/>
			<Box
				sx={{
					display: "flex",
					alignItems: "center",
					justifyContent: "center",
					minHeight: "4em",
					p: 1,
					borderRadius: 1,
				}}
			>
				<Typography
					variant="body2"
					align="center"
					sx={{ fontFamily: "monospace" }}
				>
					{currentEventDescription}
				</Typography>
			</Box>
		</Paper>
	);
};
