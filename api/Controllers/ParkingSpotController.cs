
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using api.Repositories;
using api.Models;
using api.Services;
using api.Services.Interfaces;
using api.Models.DTO;

namespace api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParkingSpotController : ControllerBase
    {
        private readonly IParkingSpotService _parkingSpotService;

        public ParkingSpotController(IParkingSpotService parkingSpotService)
        {
            _parkingSpotService = parkingSpotService;
        }

        // GetAll
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<ActionResult<IEnumerable<ParkingSpot>>> Get()
        {
            IEnumerable<ParkingSpot> spots = await _parkingSpotService.GetAll();

            if (!spots.Any())
            {
                return NoContent();
            }

            return Ok(spots);
        }

        // GetById
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ParkingSpot>> Get(int id)
        {
            ParkingSpot? spot = await _parkingSpotService.GetById(id);

            if (spot == null)
            {
                return NotFound("No such parking spot, id: " + id);
            }

            return Ok(spot);
        }

        // GetByZone
        [HttpGet("zone/{zone}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<ActionResult<IEnumerable<ParkingSpot>>> GetByZone(string zone)
        {
            IEnumerable<ParkingSpot> spots = await
                _parkingSpotService.GetByZone(zone);

            if (!spots.Any())
            {
                return NoContent();
            }

            return Ok(spots);
        }

        // Receive signal from Raspberry Pi
        [HttpPost("signal")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ParkingSpot>> OnSignal(
            [FromBody] ParkingSpotSignal signal)
        {
            ParkingSpot? spot = await _parkingSpotService.OnSignal(
                signal.Zone,
                signal.IsOccupied
            );

            if (spot == null)
            {
                return NotFound(
                    "No parking spot found in zone: " + signal.Zone
                );
            }

            return Ok(spot);
        }
    }

    // Data received from Raspberry Pi
    
}
