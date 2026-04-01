using CarRentalApi.Services;
using Microsoft.AspNetCore.Mvc;
using CarRentalApi.Models;
using CarRentalApi.DTOs;

namespace CarRentalApi.Controllers
{
    [ApiController]
    [Route("api/Car")]
    public class CarsController : ControllerBase
    {
        private readonly ICarService _carService;

        public CarsController(ICarService carService)
        {
            _carService = carService;
        }

        [HttpGet("all")]
        public IActionResult GetAllCars()
        {
            var cars = _carService.GetAll();
            return Ok(cars);
        }

        [HttpPost]
        public IActionResult CreateCar([FromBody] CreateCarDto newCar)
        {
            int newId = _carService.Create(newCar);
            return StatusCode(201, new
            {
                message = "Car is successfully created",
                carId = newId
            });
        }

        [HttpPut("{id}")]
        public IActionResult UpdateCar(int id, [FromBody] CreateCarDto updateData)
        {
            bool isUpdated = _carService.Update(id, updateData);
            if (!isUpdated)
            {
                return NotFound(new { message = $"Car with id {id} is not found"});
            }

            return Ok(new { message = "Car is successfully updated" });
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteCar(int id)
        {
            bool isDeleted = _carService.Delete(id);
            if (!isDeleted)
            {
                return NotFound(new { message = $"Car with id {id} cannot found" });
            }

            return Ok(new { message = "Car is deleted" });
        }

        [HttpGet("available")]
        public IActionResult GetAvailableCars()
        {
            var cars = _carService.GetAvailableCars();
            return Ok(cars);
        }
    }
}
