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
            return await _context.ParkingSpots.ToListAsync();
        }

        //Bør være en async return linq expression
        public async Task<IEnumerable<ParkingSpot>> GetByZone(string zone)
        {
            return await _context.ParkingSpots.Where(s => s.Zone == zone).ToListAsync();
        }

        public async Task<ParkingSpot?> GetById(int id)
        {
            return await _context.ParkingSpots.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<bool> CarLeft(ParkingSpot spot)
        {

            ParkingSpot? pSpot = await _context.ParkingSpots.FirstOrDefaultAsync(p => p.Id == spot.Id);

            if (pSpot is null) throw new ArgumentException("No such zone found");

            if (pSpot.AvailableSpots >= pSpot.Capacity) return false;

            pSpot.AvailableSpots++;
            pSpot.IsFull = false;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CarArrived(ParkingSpot spot)
        {
            var pSpot = await _context.ParkingSpots.FirstOrDefaultAsync(p => p.Id == spot.Id);

            if (pSpot is null)
                throw new ArgumentException("No such zone found");

            if (pSpot.IsFull)
                return false;

            pSpot.AvailableSpots--;

            if (pSpot.AvailableSpots <= 0)
            {
                pSpot.AvailableSpots = 0;
                pSpot.IsFull = true;
            }

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
