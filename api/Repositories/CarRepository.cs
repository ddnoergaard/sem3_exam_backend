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
        public CarRepository(bool includeData = false)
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

        public IEnumerable<Car> GetAll()
        {
            return new List<Car>(cars);
        }

        public Car? Add(string licensePlate)
        {
            Car? existingCar = GetCarByLicensePlate(licensePlate);

            if(existingCar != null)
            {
                existingCar.TimeDeparted = DateTime.Now;
                return existingCar;
            }

            Car newCar = new Car
            {
                LicensePlate = licensePlate,
                TimeArrived = DateTime.Now
            };

            newCar.Id = NextId++;
            cars.Add(newCar);
            return newCar;
        }

        public Car? GetById(int id)
        {
            return cars.FirstOrDefault(c => c.Id == id);
        }

        //public Car? UpdateTimeDeparted(int id, DateTime timeDeparted)
        //{
        //    Car? car = GetById(id);
        //    timeDeparted = DateTime.Now;
        //    if (car != null)
        //    {
        //        car.TimeDeparted = timeDeparted;
        //    }
        //    return car;
        //}

        public Car? GetCarByLicensePlate(string LicensePlate)
        {
            return cars.FirstOrDefault(c => c.LicensePlate == LicensePlate);
        }
    }
}
