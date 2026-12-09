using api.Models;

namespace api.Repositories.Interfaces
{
    public interface ICarRepository
    {
        Task<IEnumerable<Car>> GetAll();
        Task<Car?> Add(Car car);
        Task<Car?> GetById(int id);
        Task<Car?> UpdateTimeDeparted(int id, DateTime timeDeparted);
        Task<Car?> GetCarByLicensePlate(string LicensePlate);
        Task<IEnumerable<Car>> GetAllCarsByLicensePlate(string licensePlate);
    }
}
