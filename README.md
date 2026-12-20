# IOM Farming Assistant

A browser-only Blazor WebAssembly tool for comparing ore and vein farming floors.
This Sprint 1 preview shows the application shell. Import, rankings and recommendations are pending.
See the [sprint plan](SPRINTPLAN.md) and [calculation map and reference examples](CALCULATIONS.md).

## Local preview

Run `docker compose up -d --build` with Docker Compose v2 and open http://localhost:5080.
Check health with `docker compose ps`. Stop with `docker compose down`.
The optional WEB_PORT setting in .env.example changes the loopback binding.
No credentials, host .NET runtime, database, migrations or persistent server volumes are required.

## Development

Use the .NET 10 SDK (container build uses 10.0.400).
Run `dotnet build -c Release`, `dotnet test -c Release` and `dotnet format --verify-no-changes`.
For hot reload run `dotnet watch --project src/Iom.Web`.
The Web project renders in the browser. Iom.Core embeds version 3.4.6 game data and floor shares. Iom.Tests checks table integrity and default rates across 132 floors.
Use synthetic fixtures only. Keep real player exports out of Git and Docker contexts.

## Dokploy

After separate production approval, use the same compose.yaml and route HTTPS to service web on internal port 8080.
The local port is loopback-only. Choose an unused WEB_PORT if sharing a host.
The production image serves published static files with unprivileged Nginx.
The development server adds debugging and hot reload. Neither mode needs an application API.
Verify the container health, browser startup and deep links after rollout.
