using api.Models;

namespace api.Repositories.Interfaces
{
    public interface ICarRepository
    {
        IEnumerable<Car> GetAll();
        Car? Add(string licensePlate);
        Car? GetById(int id);
        //Car? UpdateTimeDeparted(int id, DateTime timeDeparted);
        Car? GetCarByLicensePlate(string LicensePlate);
    }
}
