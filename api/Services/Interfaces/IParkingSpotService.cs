using api.Models;

namespace api.Services.Interfaces
{
    public interface IParkingSpotService
    {
        Task<ParkingSpot?> OnSignal(string zone, bool signal);
        Task<IEnumerable<ParkingSpot>> GetAll();
        Task<ParkingSpot?> GetById(int id);
        Task<IEnumerable<ParkingSpot>> GetByZone(string zone);
    }
}