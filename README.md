# Medicine Expiry API

This project is an ASP.NET Core Web API that returns medicines which will expire within the next 30 days.

## Technologies Used
- ASP.NET Core Web API
- MySQL Workbench
- Entity Framework Core
- Swagger

## API Endpoint

GET /api/medicine/expiring

This API returns the following fields:

- MedicineId
- MedicineName
- ExpiryDate
- Quantity

## Database

MySQL Database: medicinedb

Table: Medicines

## How to Run

1. Clone the repository
2. Open project in Visual Studio
3. Configure MySQL connection in `appsettings.json`
4. Run the project
5. Open Swagger
