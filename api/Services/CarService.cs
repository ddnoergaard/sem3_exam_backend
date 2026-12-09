using api.Models;
using api.Repositories.Interfaces;
using api.Services.Interfaces;

namespace api.Services
{
    public class CarService : ICarService
    {
        private readonly ICarRepository _carRepo;

        public CarService(ICarRepository carRepository)
        {
            _carRepo = carRepository;
        }

        public async Task<IEnumerable<Car>> GetAllAsync()
        {
            return await _carRepo.GetAll();
        }

        public async Task<Car?> AddAsync(Car car)
        {
            IEnumerable<Car> allSessions = await _carRepo.GetAllCarsByLicensePlate(car.LicensePlate);

            Car? activeSession = HasActiveSession(allSessions);

            if (activeSession is not null)
            {
                await _carRepo.UpdateTimeDeparted(activeSession.Id, DateTime.UtcNow);
                activeSession.TimeDeparted = DateTime.UtcNow;
                return activeSession;
            }

            return await _carRepo.Add(car);
        }

        public async Task<Car?> GetByIdAsync(int id)
        {
            return await _carRepo.GetById(id);
        }

        public async Task<Car?> UpdateTimeDepartedAsync(int id)
        {
            Car? carToUpdate = await _carRepo.GetById(id);
            if (carToUpdate is null) throw new ArgumentException("No car with that Id");

            return await _carRepo.UpdateTimeDeparted(id, DateTime.UtcNow);
        }

        public async Task<Car?> GetCarByLicensePlate(string licensePlate)
        {
            return await _carRepo.GetCarByLicensePlate(licensePlate);
        }

        private Car? HasActiveSession(IEnumerable<Car> list)
        {
            Car? activeSession = list.FirstOrDefault(c => c.TimeDeparted is null);
            return activeSession is null ? null : activeSession;
        }
    }
}
