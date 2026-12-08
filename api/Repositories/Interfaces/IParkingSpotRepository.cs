using api.Models;
using System.Runtime.CompilerServices;

namespace api.Interfaces
{
    public interface IParkingSpotRepository
    {
        Task<IEnumerable<ParkingSpot>> GetAll();

        Task<IEnumerable<ParkingSpot>> GetByZone(string zone);

        Task<ParkingSpot?> GetById(int id);
        Task<bool> CarLeft(ParkingSpot spot);
        Task<bool> CarArrived(ParkingSpot spot);
    }
}