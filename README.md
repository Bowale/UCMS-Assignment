# UCMSAssignment3

ASP.NET Core MVC assignment project for demonstrating:

- `ActivityLogFilter` on `CourseController`
- `FooterFilter` applied globally in `Program.cs`
- `GlobalExceptionFilter` applied globally in `Program.cs`

## Run In VS Code

1. Open the workspace folder: `/Users/bowale/Documents/New project`
2. Open the `UCMSAssignment3` project folder in the Explorer
3. Run `dotnet build UCMSAssignment3/UCMSAssignment3.csproj`
4. Run `dotnet run --project UCMSAssignment3/UCMSAssignment3.csproj`

You can also use the included VS Code launch profile named `Launch UCMSAssignment3`.
The local development URL is pinned to `http://127.0.0.1:5198` to avoid the `localhost:0` dynamic port issue in .NET 10.

## Demo Steps

1. Visit `/Course` and check the terminal for action filter logs.
2. Confirm the UCMS footer appears on every page.
3. Click `Delete (Filter Demo)` on a course with active enrollments to trigger the global exception filter.
