using api.Interfaces;
using api.Models;
using api.Repositories;
using api.Services.Interfaces;

namespace api.Services
{
    public class ParkingSpotService : IParkingSpotService
    {
        private readonly IParkingSpotRepository _repository;

        public ParkingSpotService(IParkingSpotRepository repository)
        {
            _repository = repository;
        }

        // OnChange - true = bil ankommet, false = bil kørt
        public async Task<ParkingSpot?> OnSignal(string zone, bool signal)
        {
            ParkingSpot? spot = (await _repository.GetByZone(zone)).FirstOrDefault();
            if (spot == null)
            {
                return null;
            }

            if (signal)
            {
                await CarArrived(spot);
            }
            else
            {
                await CarLeft(spot);
            }

            return spot;
        }

        public async Task<IEnumerable<ParkingSpot>> GetAllAsync()
        {
            return (await _repository.GetAll()).ToList();
        }

        // CarArrived - tæller 1 ned
        private async Task<bool> CarArrived(ParkingSpot spot)
        {
            if (spot.IsFull) return false; //hvis zonen allerede er fuld

            try
            {
                return await _repository.CarArrived(spot);
            } catch (Exception)
            {
                return false; //hvis ingen zone bliver fundet
            }
        }

        // CarLeft - tæller 1 op igen
        private async Task<bool> CarLeft(ParkingSpot spot)
        {
            if (spot.AvailableSpots >= spot.Capacity) return false;

            try
            {
                return await _repository.CarLeft(spot);
            } catch (ArgumentException)
            {
                return false; //hvis ingen zone bliver fundet
            }
        }

        public async Task<IEnumerable<ParkingSpot>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<ParkingSpot?> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<IEnumerable<ParkingSpot>> GetByZone(string zone)
        {
            return await _repository.GetByZone(zone);
        }
    }
}