using api.Repositories.Interfaces;
using api.Models;
using Microsoft.AspNetCore.SignalR;

namespace api.Repositories
{
    public class CarRepository : ICarRepository
    {
        private List<Car> cars = new List<Car>();
        private int NextId = 1;

        // Constructor
        public CarRepository(bool includeData = true)
        {
            if (includeData)
            {
                cars.Add(new Car { Id = NextId++, LicensePlate = "TEST001" });
                cars.Add(new Car { Id = NextId++, LicensePlate = "TEST002" });
                cars.Add(new Car { Id = NextId++, LicensePlate = "TEST003" });
                cars.Add(new Car { Id = NextId++, LicensePlate = "TEST004" });
                cars.Add(new Car { Id = NextId++, LicensePlate = "TEST005" });
            }
        }

        public async Task<IEnumerable<Car>> GetAll()
        {
            return new List<Car>(cars);
        }

        public async Task<Car?> Add(Car car)
        {
            Car? existingCar = await GetCarByLicensePlate(car.LicensePlate);

            if(existingCar != null)
            {
                existingCar.TimeDeparted = DateTime.Now;
                return existingCar;
            }

            Car newCar = new Car
            {
                LicensePlate = car.LicensePlate,
                TimeArrived = DateTime.Now
            };

            newCar.Id = NextId++;
            cars.Add(newCar);
            return newCar;
        }

        public async Task<Car?> GetById(int id)
        {
            return cars.FirstOrDefault(c => c.Id == id);
        }

        public async Task<Car?> UpdateTimeDeparted(int id, DateTime timeDeparted)
        {
            cars.FirstOrDefault(c => c.Id == id).TimeDeparted = timeDeparted;
            return cars.FirstOrDefault(c => c.Id == id);
            //Car? car = await GetById(id);
            //timeDeparted = DateTime.Now;
            //if (car != null)
            //{
            //    car.TimeDeparted = timeDeparted;
            //}
            //return car;
        }

        public async Task<Car?> GetCarByLicensePlate(string LicensePlate)
        {
            return cars.FirstOrDefault(c => c.LicensePlate == LicensePlate);
        }

        public async Task<IEnumerable<Car>> GetAllCarsByLicensePlate(string licensePlate)
        {
            return cars.Where(c => c.LicensePlate == licensePlate).ToList();
        }
    }
}
