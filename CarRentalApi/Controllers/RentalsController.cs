using Microsoft.AspNetCore.Mvc;
using CarRentalApi.Services;
using CarRentalApi.DTOs;

namespace CarRentalApi.Controllers
{
    [ApiController]
    [Route("api/Rental")]
    public class RentalsController : ControllerBase
    {
        private readonly IRentalService _rentalService;

        public RentalsController(IRentalService rentalService)
        {
            _rentalService = rentalService;
        }

        [HttpPost]
        public IActionResult RentCar([FromBody] CreateRentalDto dto)
        {
            var result = _rentalService.RentCar(dto);
            if(!result.IsSuccess)
            {
                return BadRequest(new { error = result.ErrorMessage });
            }
            return StatusCode(201, new
            {
                message = "Rent is successfully done",
                rentalId = result.RentalId
            });
        }

        [HttpGet]
        public IActionResult GetAllRentals()
        {
            var rentals = _rentalService.GetAllRentals();
            return Ok(rentals);
        }

    }
}
