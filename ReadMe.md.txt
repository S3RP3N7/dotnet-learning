# TicketWeb

A service desk web app for logging and tracking support tickets.

## What it does

- Log a new ticket with a title, the number of users affected, and whether production is down
- Priority is worked out automatically:
  - Production down: P1
  - 50 or more users: P2
  - 5 to 49 users: P3
  - Fewer than 5 users: P4
- View all tickets with their Id, title, users affected, priority and status
- Close a ticket, and reopen it later

## Built with

C#, .NET 10, ASP.NET Core MVC, Entity Framework Core, SQL Server Express, xUnit

## How the project developed

I started with a console app that stored tickets in a JSON file. I then moved the data to SQL Server using ADO.NET, and later replaced that with Entity Framework Core. Seeing the same feature built three ways showed me what EF Core saves and what it costs (see `NOTES.md`). I plan to look at Dapper next.

## How to run it

1. Install the [.NET 10 SDK](https://dotnet.microsoft.com/download), Visual Studio and SQL Server Express.
2. Clone this repo.
3. Run `TicketTracker.sql` in SQL Server Management Studio. This creates the `Sandbox` database, the tables and some sample data.
4. Check the `TicketDb` connection string in `TicketWeb/appsettings.json`. It points at `localhost\SQLEXPRESS` by default, so only change it if your server is named differently.
5. Open the solution in Visual Studio, set `TicketWeb` as the startup project, and press **Ctrl+F5**. Click **Tickets** in the menu.
6. To run the unit tests, press **Ctrl+R, A** or choose **Test > Run All Tests**.

## What I learned

Dependency injection: Instead of the controller creating its own TicketContext, it asks for one in its constructor and ASP.NET Core supplies it. This means the connection string lives in appsettings.json instead of inside the code, and the controller doesn't decide how its database is built.

Unit tests: I moved the priority rules into PriorityCalculator so they can be called on their own, with just a number of users and a yes/no for production down, without running the website or touching the database. When I deliberately changed >= to >, the 50-user test failed straight away, which showed me the tests would catch that kind of mistake. 

View models: The Create form uses CreateTicketViewModel instead of Ticket because the form only needs a few fields, including "production down", which isn't stored in the database. It also stops a user from setting the priority or status themselves, and keeps the form's validation rules separate from the database model