# Hospital538

A simple hospital appointment system built with ASP.NET Core MVC and Entity Framework Core.
This is my task for Lecture 22 in the .NET diploma at Eraasoft.

## Features

- Home page with Make Appointment and View Appointments buttons.
- Doctors page with image, name and specialization for each doctor.
- Filter doctors by name or specialization.
- Pagination, 8 doctors per page.
- Book an appointment with patient name, date and time.
- Appointments page with patient name, doctor name, specialization, date and time.

## How to run

1. Download the project (Code > Download ZIP) or clone it.
2. Open `Hospital538.slnx` in Visual Studio.
3. Make sure SQL Server is installed and running.
4. Open Package Manager Console and run `Update-Database`. This creates the database and the tables.
5. Open `SeedData.sql` in SQL Server Management Studio, select the `Hospital538` database, and run it once. This adds the specializations and the doctors.
6. Press F5 to run the project.

## Notes

- The connection string is in `Data/ApplicationDbContext.cs`. Change the server name if yours is different.
- Doctor images are in `wwwroot/images/doctors`.
