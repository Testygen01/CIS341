# CIS341, Interactive Web Programming with .NET

Coursework from CIS341 at UW-Stevens Point, a blog content management application built across the semester in ASP.NET Core. The labs build the same application step by step, from Razor Pages foundations to a data backed MVC app with user roles, and the checkpoints are the graded project milestones.

## Stack

- .NET 7 and ASP.NET Core MVC, with Razor Pages enabled
- Entity Framework Core 7 with SQL Server LocalDB
- Bootstrap and jQuery for the front end

## What it does

A web blog where visitors read posts, members join the conversation and administrators run the site.

- Visitors: browse recent posts, read a specific post, see comment and reaction counts
- Members: comment on posts, edit and remove their own comments, reply to other members, like or dislike posts and comments
- Administrators: create, edit and remove posts, moderate comments and reactions, block members who disrupt the community

## How it is organized

- Lab 3 and Lab 4: Razor Pages foundations
- Lab 5: the blog as an MVC application, with controllers, models and views
- Lab 6: the full application, EF Core with SQL Server, database seeding, admin routes and reactions
- Lab 8 and Lab 11: continued work on the same application
- Checkpoint 2 and Checkpoint 3: the project milestones

## Run it

The complete application is the Lab 6 project.

1. Open `CIS341-Lab6/CIS341-Lab6.sln` in Visual Studio 2022
2. Apply the migrations with `Update-Database` in Package Manager Console
3. Run the app. Sample data is seeded on startup.

The connection string in `appsettings.json` points at SQL Server LocalDB, so no server setup is needed.
