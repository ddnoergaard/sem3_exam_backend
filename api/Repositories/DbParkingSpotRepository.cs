using api.Data;
using api.Interfaces;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repositories
{
    public class DbParkingSpotRepository : IParkingSpotRepository
    {
        private readonly ZpotOnDbContext _context;

        public DbParkingSpotRepository(ZpotOnDbContext context)
        {
            _context = context;
        }

        //Bør være en async return linq expression
        public async Task<IEnumerable<ParkingSpot>> GetAll()
        {
            return _context.ParkingSpots.ToList();
        }

        //Bør være en async return linq expression
        public async Task<IEnumerable<ParkingSpot>> GetByZone(string zone)
        {
            return _context.ParkingSpots.Where(s => s.Zone == zone);
        }

        public async Task<ParkingSpot?> GetById(int id)
        {
            return await _context.ParkingSpots.FirstOrDefaultAsync(p => p.Id == id);
        }

    }
}
