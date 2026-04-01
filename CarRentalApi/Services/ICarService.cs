using CarRentalApi.DTOs;

namespace CarRentalApi.Services
{
    public interface ICarService
    {
        IEnumerable<CarResponseDto> GetAll();
        int Create(CreateCarDto car);
        bool Update(int id, CreateCarDto car);
        bool Delete(int id);
        IEnumerable<CarResponseDto> GetAvailableCars();
    }
}
