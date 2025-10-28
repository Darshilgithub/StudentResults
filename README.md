# StudentResults

## Project Title
**StudentResults** – A student management system built with ASP.NET Core MVC and MySQL.

---

## Description
StudentResults is a web application for managing students, courses, and results.  
It allows:

- Viewing, adding, editing, and deleting students (admin only)  
- Recording student results for courses  
- Viewing student transcripts with GPA calculation  
- Managing courses and their credits  
- Session-based admin login to protect sensitive operations  

The project uses **Entity Framework Core** for database operations and **Bootstrap** for responsive UI.

---

## Installation

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)  
- [MySQL Server](https://dev.mysql.com/downloads/mysql/)  
- Optional: Visual Studio 2022 or VS Code  

### Setup
1. Clone/Copy project
2. Update `appsettings.json` connection string if necessary
3. Run:
   dotnet ef migrations add InitialCreate
   dotnet ef database update
4. Run app:
   dotnet run

### Demo Admin
- Username: admin
- Password: Admin@123

### Notes
- For production security, use ASP.NET Identity and secure secrets.
