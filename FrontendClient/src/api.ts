import axios from "axios";
import type { components } from "./types/backend-api-types";

const API_BASE = "http://localhost:5069/api";

type MatchStats = components["schemas"]["MatchStats"];

export interface ApiResponse<T> {
	success: boolean;
	data: T | null;
	error: string | null;
}

export const fetchSampleStats = async (): Promise<ApiResponse<MatchStats>> => {
	try {
		const response = await axios.get<MatchStats>(`${API_BASE}/samplestats`);
		return { success: true, data: response.data, error: null };
	} catch (error: unknown) {
		let errorMessage = "Failed to load sample stats";
		if (axios.isAxiosError<string>(error)) {
			errorMessage = error.response?.data || error.message;
		} else if (error instanceof Error) {
			errorMessage = error.message;
		}

		return {
			success: false,
			data: null,
			error: errorMessage,
		};
	}
};

export const uploadLogFile = async (
	file: File
): Promise<ApiResponse<MatchStats>> => {
	const formData = new FormData();
	formData.append("file", file);

	try {
		const response = await axios.post<MatchStats>(
			`${API_BASE}/upload`,
			formData
		);
		return { success: true, data: response.data, error: null };
	} catch (error: unknown) {
		let errorMessage = "Upload Failed";
		if (axios.isAxiosError<string>(error)) {
			errorMessage = error.response?.data || error.message;
		} else if (error instanceof Error) {
			errorMessage = error.message;
		}

		return {
			success: false,
			data: null,
			error: errorMessage,
		};
	}
};
