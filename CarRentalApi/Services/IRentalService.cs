using CarRentalApi.Models;
using CarRentalApi.DTOs;

namespace CarRentalApi.Services
{
    public interface IRentalService
    {
        (bool IsSuccess, string ErrorMessage, int? RentalId) RentCar(CreateRentalDto dto);

        IEnumerable<RentalResponseDto> GetAllRentals();

    }
}
