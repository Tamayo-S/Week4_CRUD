# Student Queue Management System

## Project Overview
A desktop application developed using C# Windows Forms and SQL Server LocalDB. It integrates the Week 3 GUI with the Week 4 database CRUD operations for the Week 5 Midterm Defense.

## Prerequisites
- Visual Studio with .NET Desktop Development
- SQL Server Express LocalDB
- Microsoft.Data.SqlClient NuGet package

## Database Setup
1. Open SQL Server Object Explorer in Visual Studio.
2. Connect to `(localdb)\MSSQLLocalDB`.
3. Open and execute `setup.sql`.
4. Verify that StudentDB and the Students table exist.

## Running the Application
1. Clone or download this repository.
2. Open the solution in Visual Studio.
3. Restore the NuGet packages.
4. Build the solution.
5. Press F5 to run the application.

## Features
- Add, view, update, and delete student records.
- Required field and length validation.
- Numeric and year level validation.
- Parameterized SQL queries.
- Database error handling.
- Deletion confirmation.

## Class Structure
- **Form1** — Handles the user interface, input validation, and event handlers.
- **StudentRepository** — Handles database connections and CRUD operations.
- **Program** — Serves as the application entry point.

## Academic Activity
National Teachers College

BSIT | ITELEC2 — C# Language

Week 5 — Milestone 1: Midterm Preparation and Defense
