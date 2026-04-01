using CarRentalApi.Models;
using CarRentalApi.DTOs;
using Dapper;
using Npgsql;
using System.Data;

namespace CarRentalApi.Services
{
    public class RentalService : IRentalService
    {
        private readonly string _connectionString; //дані можна записати лише один раз і більше змінювати не можна

        public RentalService(IConfiguration configuration) //автоматично читає json і повертає сюди у вигляді об'єкта
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection"); //шукає в json рядок з такою назвою і отримує логін, пароль тд
        }
        public (bool IsSuccess, string ErrorMessage, int? RentalId) RentCar(CreateRentalDto dto) //кажемо що клас поверне три змінні
        {
            using (var connection = new NpgsqlConnection(_connectionString)) //підключення до БД
            {
                connection.Open(); //вручну робимо зв'язок між кодом і БД
                using (var transaction = connection.BeginTransaction()) //відправляє в апку sql запити, але не записує на пам'ять до Commit
                {
                    try
                    {
                        string checkCarsSql = "SELECT * FROM Cars WHERE Id = @Id FOR UPDATE;"; 
                        var car = connection.QuerySingleOrDefault<Car>(checkCarsSql, new { Id = dto.CarId },//query - хочемо отримати дані
                            transaction); //<car> - автоматично розкладає в клас всі властивості, transaction каже, що цу не окремий запит, а частина транзакції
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
                        connection.Execute(updateCarSql, new { CarId = dto.CarId }, transaction); //Execute - повертає кількість змінених рядків

                        transaction.Commit(); //бере всі зміни з оперативної пам'яті і записує в жорсткий диск сервера 
                        return (true, string.Empty, newRentelId);
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback(); //очищає буфер оперативної пам'яті апки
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
