using api.Interfaces;
using api.Models;
namespace api.Repositories
{
    public class ParkingSpotRepository : IParkingSpotRepository
    {
        private List<ParkingSpot> parkingSpots = new List<ParkingSpot>();
        private int NextId = 1;

        // Constructor - tilføjer test data hvis includeData er true
        public ParkingSpotRepository(bool includeData = true)
        {
            if (includeData)
            {
                // Zone A
                parkingSpots.Add(new ParkingSpot { Id = NextId++, Zone = "A", Capacity = 6, AvailableSpots = 4 });

                // Zone B
                parkingSpots.Add(new ParkingSpot { Id = NextId++, Zone = "B", Capacity = 10, AvailableSpots = 5 });

                // Zone C
                parkingSpots.Add(new ParkingSpot { Id = NextId++, Zone = "C", Capacity = 4, AvailableSpots = 4 });
            }
        }

        //Methods

        // GetAll method
        public async Task<IEnumerable<ParkingSpot>> GetAll()
        {
            return new List<ParkingSpot>(parkingSpots);
        }

        // GetByZone method
        public async Task<IEnumerable<ParkingSpot>> GetByZone(string zone)
        {
            List<ParkingSpot> TempList = new List<ParkingSpot>(parkingSpots.Where(spot => spot.Zone == zone));
            return TempList;
        }

        // GetById method
        public async Task<ParkingSpot?> GetById(int id)
        {
            ParkingSpot? spot = parkingSpots.FirstOrDefault(spot => spot.Id == id);
            return spot is not null ? spot : null;
        }

        public async Task<bool> CarLeft(ParkingSpot spot)
        {
            foreach (ParkingSpot s in parkingSpots)
            {
                if (s.Id == spot.Id)
                {
                    if (s.AvailableSpots >= s.Capacity) return false;

                    s.AvailableSpots++;
                    s.IsFull = false;
                    return true;
                }
            }
            throw new ArgumentException("No such zone found");
        }

        public async Task<bool> CarArrived(ParkingSpot spot)
        {
            foreach (ParkingSpot s in parkingSpots)
            {
                if (s.Id == spot.Id)
                {
                    if (s.IsFull) return false; //zone fuld

                    s.AvailableSpots--;

                    if (s.AvailableSpots <= 0)
                    {
                        s.AvailableSpots = 0;
                        s.IsFull = true;
                        return false;
                    }

                    return true;
                }
            }
            throw new ArgumentException("No such zone found");
        }
    }
}