import React from "react";
import Card from "@mui/material/Card";
import CardContent from "@mui/material/CardContent";
import Typography from "@mui/material/Typography";
import Box from "@mui/material/Box";
import type { SvgIconProps } from "@mui/material/SvgIcon";
import { getColorFromTitle } from "../helpers/colorHelpers";

interface FunFactCardProps {
	title: string;
	playerName: string;
	description: React.ReactNode;
	icon: React.ReactElement<SvgIconProps>;
}

export const FunFactCard: React.FC<FunFactCardProps> = ({
	title,
	playerName,
	description,
	icon,
}) => {
	const cardColor = getColorFromTitle(title);

	return (
		<Card
			elevation={4}
			sx={{
				height: "100%",
				borderTop: 6,
				borderColor: cardColor,
				textAlign: "center",
				transition: "transform 0.2s",
				"&:hover": {
					transform: "translateY(-4px)",
				},
			}}
		>
			<CardContent>
				<Box
					sx={{
						display: "flex",
						justifyContent: "center",
						mb: 1,
						color: cardColor,
					}}
				>
					{React.isValidElement(icon)
						? React.cloneElement(icon, {
								sx: { fontSize: 40 },
							})
						: icon}
				</Box>
				<Typography color="textSecondary" gutterBottom variant="h6">
					{title}
				</Typography>
				<Typography variant="h4" component="div" sx={{ fontWeight: "bold" }}>
					{playerName}
				</Typography>
				<Typography variant="body1" sx={{ mt: 1 }}>
					{description}
				</Typography>
			</CardContent>
		</Card>
	);
};
