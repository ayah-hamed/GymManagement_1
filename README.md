# Route Gym Management — MVC Session 02

This standalone demo reconstructs the taught material from the supplied Session 02 slides, Gym requirements and Route frontend. It is not a copy of the instructor's live source or recording.

## Requirements
- Visual Studio 2022 (17.12 or later) with the ASP.NET and web development workload, or .NET 9 SDK plus an editor.
- SQL Server LocalDB (Windows) or a running SQL Server instance.
- Restore NuGet packages with internet access.

## Run using Visual Studio
1. Extract this ZIP to a normal folder (do not open files from inside the ZIP).
2. Open GymManagement.sln. Wait until package restore finishes.
3. Open appsettings.json and confirm the connection string. The default is Windows LocalDB, with a separate database name for each session. If the course uses SQL Server Express or another named instance, use your own SQL Server name in place of (localdb)\MSSQLLocalDB. Keep JSON backslashes escaped.
4. Open Tools > NuGet Package Manager > Package Manager Console. Select GymManagement in the Default Project drop-down.
5. Run these two commands, in order, once for this project:
   ```powershell
   Add-Migration InitialCreate
   Update-Database
   ```
   The first command creates the actual Migrations folder and model snapshot from the C# model. The second applies the migration to SQL Server.
   Do not repeat Add-Migration InitialCreate if it has already succeeded; just run Update-Database if needed.
6. Run with Ctrl+F5. Browse to /Plan or click Plans. The first run seeds four plans from Data/Seed/plans.json.
7. Close the app before making schema changes.

## Alternative: command line (from the extracted project folder)
```bash
dotnet restore
dotnet tool restore
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

## Scope

- Session 2: C# entities, EF Core DbContext, Fluent API configurations, relationship mapping, migration setup, seed JSON, PlanController.Index, Razor cards, shared layout, ViewStart and ViewImports.
- Read-only Plans page, with display-only Edit and Activate/Deactivate buttons reserved for Session 3.
- Other gym modules are marked as future work, since the demo is about the Plan listing.

## Verification before submitting
- Build > Build Solution: no build errors.
- Run the migration commands; confirm tables exist in SQL Server.
- Open /Plan; see Basic, Standard (inactive), Premium and Annual plans.
- Confirm the price and duration come from the database, not hard-coded HTML cards.

- Try /Plan/Edit/1: Session 2 should not implement the edit action.
- Check the Razor @foreach and active/inactive badges.

## Notes for your course submission
- The slides do not provide the original code files or framework version. This is a reconstruction, targeted to .NET 9 / EF Core 9.0.11. If your instructor uses another .NET version, align the target, EF packages and ef tool version together.
- No compiled binaries, instructor recording, or generated migration are included. Generate the migration locally and build/test before submitting. This workspace did not have a .NET SDK or SQL Server, so runtime compilation and database integration were not verified here.
- The supplied design assets were reused. The four sample plans match the Session 2 screenshot rather than the five example HTML cards in the ZIP.
- The requirements describe the entire future app. Entity/database-level constraints are included where appropriate; future CRUD and business workflows (membership assignment, cancellation, automatic EndDate calculation, full member/trainer form validation, trainer deletion rules) are intentionally not built in this checkpoint.
- This training demo has no authentication yet and is intended for local development only.
- The seed code inserts sample plans only if the Plans table is empty.
