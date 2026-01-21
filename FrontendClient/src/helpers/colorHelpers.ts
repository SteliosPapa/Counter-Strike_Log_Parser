export const COLOR_POOL = [
	"#1976d2", // Blue
	"#9c27b0", // Purple
	"#2e7d32", // Green
	"#ed6c02", // Orange
	"#d32f2f", // Red
	"#0288d1", // Light Blue
	"#7b1fa2", // Deep Purple
	"#388e3c", // Dark Green
	"#f57c00", // Dark Orange
	"#c2185b", // Pink
];

export const getColorFromTitle = (title: string): string => {
	let hash = 0;
	for (let i = 0; i < title.length; i++) {
		hash = title.charCodeAt(i) + ((hash << 5) - hash);
	}
	const index = Math.abs(hash) % COLOR_POOL.length;
	return COLOR_POOL[index];
};
