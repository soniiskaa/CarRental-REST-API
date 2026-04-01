using System.Data;
using CarRentalApi.Models;
using CarRentalApi.DTOs;
using Dapper;
using Npgsql;

namespace CarRentalApi.Services
{
    public class CarService : ICarService
    {
        private readonly string _connectionString;

        public CarService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IEnumerable<CarResponseDto> GetAll()
        {
            using(var connection = new NpgsqlConnection(_connectionString))
            {
                return connection.Query<CarResponseDto>("SELECT Id, Model, Brand, DailyPrice, IsAvailable FROM Cars;").ToList();
            }
        }

        public int Create(CreateCarDto car)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                string sql = "INSERT INTO Cars (Brand, Model, DailyPrice) VALUES(@Brand, @Model, @DailyPrice) RETURNING Id;";
                return connection.QuerySingle<int>(sql, car);
            }
        }

        public bool Update(int id, CreateCarDto car)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                string sql = "UPDATE Cars SET Brand = @Brand, Model = @Model, DailyPrice = @DailyPrice WHERE Id = @Id;";
                int rowsAffected = connection.Execute(sql,
                    new { Brand = car.Brand, Model = car.Model, DailyPrice = car.DailyPrice, Id = id });
                return rowsAffected > 0;
            }
        }

        public bool Delete(int id)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                string sql = "DELETE FROM Cars WHERE Id = @Id;";
                int rowsAffected = connection.Execute(sql, new { Id = id });
                return rowsAffected > 0;
            }
        }

        public IEnumerable<CarResponseDto> GetAvailableCars()
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                return connection.Query<CarResponseDto>("SELECT Id, Brand, Model, DailyPrice, IsAvailable FROM Cars c WHERE c.IsAvailable = TRUE;").ToList();
            }
        }
    }
}
