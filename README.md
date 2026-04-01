# Car Rental REST API

A fully functional RESTful Web API for a car rental business, built with **ASP.NET Core**. This project demonstrates clean architecture, database interactions using Dapper, and transaction management.

## Technologies Used
* **C# / .NET 8** (or your version)
* **PostgreSQL** (Database)
* **Dapper** (Micro-ORM)
* **Swagger** (API Documentation)

## Features
* **Cars Management:** Add, delete, update, and view all cars.
* **Availability Tracking:** Automatically filter available cars for rent.
* **Rental System:** Rent a car, automatically calculate the total price based on rent days, and update the car's availability status.
* **Transaction Safety:** Rental logic is wrapped in SQL transactions to prevent data corruption.
* **Relational Data:** Complex SQL `JOIN` queries to return user-friendly rental receipts.

## How to Run
1. Clone the repository.
2. Create a PostgreSQL database named `CarRentalDb`.
3. Update the `appsettings.json` file with your database password.
4. Run the API and open `https://localhost:<port>/swagger` to test endpoints.
