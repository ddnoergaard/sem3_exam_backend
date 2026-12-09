using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using api.Repositories;
using api.Models;
using api.Repositories.Interfaces;
using api.Services.Interfaces;
using System.Diagnostics;

namespace api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarController : ControllerBase
    {
        private readonly ICarRepository _carRepository;
        private readonly ICarService _carService;
        

        public CarController(ICarRepository carRepository, ICarService carService)
        {
            _carRepository = carRepository;
            _carService = carService;
        }

        // GetAll
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<ActionResult<IEnumerable<Car>>> Get()
        {
            IEnumerable<Car> cars = await _carService.GetAllAsync();

            if (!cars.Any())
            {
                return NoContent();
            }

            return Ok(cars);
        }

        // GetById
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Car>> Get(int id)
        {
            Car? car = await _carService.GetByIdAsync(id);

            if (car == null)
            {
                return NotFound("No such car, id: " + id);
            }

            return Ok(car);
        }

        // Add
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<ActionResult<Car>> Add([FromBody] string licensePlate)
        {
            Car? addedCar = new();
            try
            {
                addedCar = await _carService.AddAsync(licensePlate.ToLower());
            } catch (ArgumentException ex)
            {
                return BadRequest("Couldn't find license plate");
            }
            

            if (addedCar == null)
            {
                return BadRequest("Could not add car.");
            }

            return CreatedAtAction(
                nameof(Get),
                new { id = addedCar.Id },
                addedCar
            );
        }
    }
}