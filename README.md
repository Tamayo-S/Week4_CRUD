# Student Management System

## System Overview

The Student Management System is a desktop application developed
using C# Windows Forms and SQL Server LocalDB. It allows authorized
users to manage student records through CRUD operations.

## Features

- Secure login with salted PBKDF2 password hashing
- Add, view, update, and delete student records
- Student name and year-level validation
- Course setting storage and retrieval
- CSV report generation
- Application versioning
- Failed login and file operation logging
- ClickOnce deployment

## Technologies Used

- C#
- .NET 10
- Windows Forms
- SQL Server LocalDB
- Microsoft.Data.SqlClient
- Visual Studio
- Git and GitHub
- ClickOnce

## Prerequisites

- 64-bit Windows computer
- SQL Server LocalDB
- Visual Studio with .NET desktop development workload
  (for development)
- .NET 10 SDK (for building from source)

## Database Setup

1. Open SQL Server Object Explorer in Visual Studio.
2. Connect to (localdb)\MSSQLLocalDB.
3. Open and execute setup.sql on a fresh database.
4. Verify that StudentDB contains the following tables:
   - dbo.Students
   - dbo.Users
5. Ask the developer to securely provision an authorized user
   account before launching the application.

Passwords must not be stored in plain text or included
in the source code.

## Running from Source

1. Clone or download this repository.
2. Open the project in Visual Studio.
3. Restore the required NuGet packages.
4. Complete the database setup.
5. Build the solution.
6. Run the application using Ctrl + F5.
7. Log in using an authorized account.

## ClickOnce Installation

1. Obtain the published application folder.
2. Complete the LocalDB and user account setup.
3. Run setup.exe.
4. Complete the installation.
5. Launch the Student Management System.

## User Guide

### Login
Enter your authorized username and password.

### Student Management
Use the Add, Update, Delete, and Clear buttons
to manage student information.

### Save Course Setting
Enter a course and click the Save button beside
the Course field.

### Export Report
Click Export CSV and select a destination folder.

## System Architecture

- Program.cs - Application startup and navigation
- LoginForm.cs - Login interface
- Form1.cs - Main interface and input validation
- StudentRepository.cs - Student database operations
- AuthRepository.cs - User authentication
- PasswordHelper.cs - Password hashing and verification
- SettingsHelper.cs - File handling
- AppLogger.cs - System error logging

## File Storage

Settings and log files are located in:

%appdata%\Week4_CRUD

Files:
- settings.txt
- app.log

Passwords are not recorded in the application log.

## Version History

- Version 1.0.0 - Initial deployment
- Version 1.0.1 - Version and application title update
- Week 7-8 - Improved student name validation

## Testing

The system is subject to regression testing and User
Acceptance Testing. Actual results and findings are
recorded in the accompanying project documentation.

## Known Limitations

- Automatic online updates are disabled.
- SQL Server LocalDB requires separate configuration.
- ClickOnce manifests are unsigned.
- A vulnerable NuGet dependency remains unresolved.
- Installation on a separate Windows account has not
  been verified.
- Independent pull request review remains pending.
- Secure account provisioning requires developer assistance.

## Maintenance

Future changes should be implemented using feature branches,
tested, reviewed, and committed before integration.

Application logs should be monitored, and previous stable
releases should be retained for rollback.

## Developer

Sophia Ashley A. Tamayo

Bachelor of Science in Information Technology
National Teachers College

ITELEC2 - C# Language
Week 7-8 Final System Activity
