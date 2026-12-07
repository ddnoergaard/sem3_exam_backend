using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using api.Repositories;
using api.Models;

namespace api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarController : ControllerBase
    {
        private readonly CarRepository _carRepository;

        public CarController(CarRepository carRepository)
        {
            _carRepository = carRepository;
        }

        // GetAll
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult<IEnumerable<Car>> Get()
        {
            IEnumerable<Car> cars = _carRepository.GetAll();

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
        public ActionResult<Car> Get(int id)
        {
            Car? car = _carRepository.GetById(id);

            if (car == null)
            {
                return NotFound("No such car, id: " + id);
            }

            return Ok(car);
        }

        // Add
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public ActionResult<Car> Add([FromBody] string licensePlate)
        {
            Car? addedCar = _carRepository.Add(licensePlate);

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