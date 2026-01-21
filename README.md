# GoodCrocobot - CS Log Parser

A high-performance Counter-Strike log parser and match statistics visualizer.

## Tech Stack

- **Backend:** .NET 9 (C#) Web API
- **Frontend:** React + TypeScript + Vite
- **Package Manager:** Bun
- **Styling:** Material UI (MUI)

## Getting Started

### Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download)
- [Bun](https://bun.sh/)

### Running the Backend

1. Open your terminal in the root directory.
2. Navigate to the project folder:
   ```bash
   cd GoodCrocobot
   ```
3. Run the application:
   ```bash
   dotnet run
   ```
   The API will be available at `http://localhost:5069` (or the port specified in your console output) and Swagger documentation at `http://localhost:5069/swagger/`.

### Running the Frontend

1. Open a new terminal in the root directory.
2. Navigate to the client folder:
   ```bash
   cd FrontendClient
   ```
3. Install dependencies:
   ```bash
   bun install
   ```
4. Start the **Vite** development server:
   ```bash
   bun run dev
   ```
   The UI will be served at `http://localhost:5173`.

---

## Future Features and Considerations

- **Service Refactoring:** Split the `CsLogParsingService` into specialized classes for each feature (combat, map events, admin commands, etc). This would move event-specific logic into dedicated classes to improve maintainability as the feature sets grow.
- **Decoupled DTOs:** Even though returning domain models directly is pragmatic for this size of a project, we should transition to using DTOs (Data Transfer Objects) for the controller layer. This decouples the API contract from internal state, prevents accidental data exposure, and allows independent evolution.
- **Memory vs. Streaming:** Currently, the parser loads the log into memory for simplicity (~10k lines). For larger logs, we can consider shifting to a stream-based, line-by-line processing model (very easy to change as the backend's implementation is already compatible) to minimize memory footprint.
- **More Analytics:** Add tracking for server administrator commands (e.g., manual pauses, team swaps, or configuration changes) for a more precise match history.
- **Validation:** Perform smarter backend file validation to ensure uploaded files are genuine CS logs.
- **Tactical Map Visualization:** Integrate map background images into the UI and plot player coordinates to show player positions, kill locations and even tactical heatmaps.
