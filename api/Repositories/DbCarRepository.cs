using api.Data;
using api.Models;
using api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace api.Repositories
{
    public class DbCarRepository : ICarRepository
    {
        private readonly ZpotOnDbContext _context;

        public DbCarRepository(ZpotOnDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Car>> GetAll()
        {
            return await _context.Cars.ToListAsync();
        }

        public async Task<Car?> Add(Car car)
        {
            await _context.Cars.AddAsync(car);
            await _context.SaveChangesAsync();
            return car;
        }

        public async Task<Car?> GetById(int id)
        {
            return await _context.Cars.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Car?> UpdateTimeDeparted(int id, DateTime timeDeparted)
        {
            Car? car = await _context.Cars.FirstOrDefaultAsync(c => c.Id == id);
            car.TimeDeparted = timeDeparted;
            await _context.SaveChangesAsync();
            return car;
        }

        public async Task<Car?> GetCarByLicensePlate(string LicensePlate)
        {
            return await _context.Cars.FirstOrDefaultAsync(c => c.LicensePlate == LicensePlate);
        }

        public async Task<IEnumerable<Car>> GetAllCarsByLicensePlate(string licensePlate)
        {
            return await _context.Cars.Where(c => c.LicensePlate == licensePlate).ToListAsync();
        }
    }
}
