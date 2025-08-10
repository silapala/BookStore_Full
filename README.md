# BookStore Full (ASP.NET Core MVC)

This is a more complete BookStore sample prepared for quick delivery. It includes:

- ASP.NET Core MVC with Identity (user registration/login)
- Admin area for managing books (Admin role required)
- Cart stored in session, Checkout creates Orders in DB
- EF Core + SQLite (database file: bookstore_full.db)
- Seeding on first run (creates sample books and admin user)

Admin login (seeded on first run):
- Email: admin@bookstore.test
- Password: Admin123!

Usage:
1. Install .NET 8 SDK.
2. From project folder:
   dotnet restore
   dotnet run
3. The app will call EnsureCreated() and seed the database automatically on first run.
4. Open https://localhost:5001 or http://localhost:5000

Notes:
- No EF migrations necessary; EnsureCreated used for quick setup.
- If you want a pre-built DB file instead, tell me and I'll include bookstore_full.db.
