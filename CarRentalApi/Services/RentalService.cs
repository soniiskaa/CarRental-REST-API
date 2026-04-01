using CarRentalApi.Models;
using CarRentalApi.DTOs;
using Dapper;
using Npgsql;
using System.Data;

namespace CarRentalApi.Services
{
    public class RentalService : IRentalService
    {
        private readonly string _connectionString; 

        public RentalService(IConfiguration configuration) 
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        public (bool IsSuccess, string ErrorMessage, int? RentalId) RentCar(CreateRentalDto dto) 
        {
            using (var connection = new NpgsqlConnection(_connectionString)) 
            {
                connection.Open(); 
                using (var transaction = connection.BeginTransaction()) 
                {
                    try
                    {
                        string checkCarsSql = "SELECT * FROM Cars WHERE Id = @Id FOR UPDATE;"; 
                        var car = connection.QuerySingleOrDefault<Car>(checkCarsSql, new { Id = dto.CarId },
                            transaction); 
                        if (car == null)
                        {
                            return (false, $"Cannot find car with Id {dto.CarId}", null);
                        }

                        if (!car.IsAvailable)
                        {
                            return (false, $"Car {car.Brand} {car.Model} is already rented", null);
                        }

                        decimal calculatedPrice = car.DailyPrice * dto.RentDays;

                        string insertRentalSql = @"
                            INSERT INTO Rentals (CarId, ClientName, RentDays, TotalPrice)
                            VALUES (@CarId, @ClientName, @RentDays, @TotalPrice)
                            RETURNING Id;";
                        int newRentelId = connection.QuerySingle<int>(insertRentalSql, new 
                        {
                            CarId = dto.CarId,
                            ClientName = dto.ClientName,
                            RentDays = dto.RentDays,
                            TotalPrice = calculatedPrice
                        }, transaction);
                        string updateCarSql = "UPDATE Cars SET IsAvailable = FALSE WHERE Id = @CarId;";
                        connection.Execute(updateCarSql, new { CarId = dto.CarId }, transaction); 

                        transaction.Commit(); 
                        return (true, string.Empty, newRentelId);
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback(); 
                        return (false, $"Database Eror: {ex.Message}", null);
                    }
                }
            }
        }

        public IEnumerable<RentalResponseDto> GetAllRentals()
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                string sql = @"
                    SELECT r.Id AS RentalId, r.ClientName, r.RentDays, r.TotalPrice, r.RentDate, c.Brand, c.Model
                    FROM Rentals r
                    INNER JOIN Cars c ON r.CarId = c.Id
                    ORDER By r.RentDate DESC;";
                return connection.Query<RentalResponseDto>(sql).ToList();
            }
        }
    }
}
