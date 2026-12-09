using api.Models;

namespace api.Services.Interfaces
{
    public interface ICarService
    {
        Task<Car?> AddAsync(string licensePlate);
        Task<IEnumerable<Car>> GetAllAsync();
        Task<Car?> GetByIdAsync(int id);
        Task<Car?> GetCarByLicensePlate(string licensePlate);
        Task<Car?> UpdateTimeDepartedAsync(int id);
    }
}