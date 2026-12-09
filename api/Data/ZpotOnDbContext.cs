using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Data
{
    public class ZpotOnDbContext : DbContext
    {
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Car> Cars { get; set; }
        public DbSet<ParkingSpot> ParkingSpots { get; set; }
        public ZpotOnDbContext(DbContextOptions<ZpotOnDbContext> options) : base(options)
        {
            
        }
    }
}
