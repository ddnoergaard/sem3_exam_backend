using api.Models;
using api.Repositories;
using api.Repositories.Interfaces;

namespace api.Services
{
    public class CarService
    {
        private readonly ICarRepository _carRepository;

        public CarService(ICarRepository carRepository)
        {
            _carRepository = carRepository;
        }
    }
}
