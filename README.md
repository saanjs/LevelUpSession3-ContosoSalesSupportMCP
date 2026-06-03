
# Contoso Sales Support MCP

This repository contains the Contoso Sales Support sample application and related projects used in the LevelUp Session 3 MCP workshop. It targets .NET 10 and is intended as a learning/demo codebase showing best practices and patterns for building modern .NET applications.

## Key details

- Target framework: .NET 10
- IDE: Visual Studio 2026 (recommended) or the .NET SDK CLI
- Repo root: C:\Data\Projects\Agentic\LevelUp\Session3\Backup\ContosoSalesSupportMCP

## Getting started

Prerequisites

- .NET 10 SDK installed: https://dotnet.microsoft.com/
- Visual Studio 2026 (optional, recommended for debugging and IDE features)
- Git (for working with the repository)

Build and run with the .NET CLI

1. Open a terminal at the repository root.
2. Restore and build the solution:

   dotnet restore
   dotnet build

3. Run a startup project (replace <Project.Path> with the actual project path if needed):

   dotnet run --project src/YourStartupProject/YourStartupProject.csproj

Running in Visual Studio

- Open the solution with Visual Studio 2026 and use the IDE controls to build, run and debug.

Testing

- If the repository contains test projects, run them with:

  dotnet test

Project structure (example)

- src/      - Application and library projects
- tests/    - Unit and integration tests
- docs/     - Documentation and workshop notes

Adjust paths above to match the actual layout in this repository.

Contributing

- Fork the repository, create a feature branch, make changes and open a pull request against the `master` branch.
- Keep changes focused and include tests where appropriate.

License

- Check the repository for a LICENSE file. If none exists, add one before publishing.

Notes

- This README is a template — update the "Run" and "Project structure" sections to reflect the actual project names and startup project in this repository.

