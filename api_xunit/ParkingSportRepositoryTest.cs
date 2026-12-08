using api.Models;
using api.Repositories;

namespace api_xunit
{
    public class ParkingSpotRepositoryTest
    {
        [Fact]
        public async Task GetAll_WithTestData_ReturnsThreeSpots()
        {
            // Arrange
            ParkingSpotRepository repo = new ParkingSpotRepository(includeData: true);

            // Act
            List<ParkingSpot> actual = (await repo.GetAll()).ToList();

            // Assert
            Assert.Equal(3, actual.Count);
        }

        [Fact]
        public async Task GetAll_WithoutTestData_ReturnsEmptyList()
        {
            //Arrange
            ParkingSpotRepository repo = new ParkingSpotRepository(includeData: false);

            // Act
            List<ParkingSpot> actual = (await repo.GetAll()).ToList();

            // Assert
            Assert.Equal(0, actual.Count);
        }

        [Fact]
        public async Task GetByZone_ZoneB_ReturnsOneSpot()
        {
            // Arrange
            ParkingSpotRepository repo = new ParkingSpotRepository(includeData: true);

            // Act
            List<ParkingSpot> actual = (await repo.GetByZone("B")).ToList();

            // Assert
            ParkingSpot spot = Assert.Single(actual);
            Assert.Equal(10, spot.Capacity);
        }



        [Fact]
        public async Task GetByZone_UnknownZone_ReturnsEmptyList()
        {
            // Arrange
            ParkingSpotRepository repo = new ParkingSpotRepository(includeData: true);

            // Act
            List<ParkingSpot> actual = (await repo.GetByZone("X")).ToList();

            // Assert
            Assert.Empty(actual);
        }


        [Fact]
        public async Task GetById_ExistingId_ReturnsSpot()
        {
            // Arrange
            ParkingSpotRepository repo = new ParkingSpotRepository(includeData: true);

            // Act
            ParkingSpot? actual = await repo.GetById(2);

            // Assert
            // Assert
            Assert.True(actual != null);
            Assert.Equal("B", actual!.Zone);
        }

        [Fact]
        public async Task GetById_UnknownId_ReturnsNull()
        {
            // Arrange
            ParkingSpotRepository repo = new ParkingSpotRepository(includeData: true);

            // Act
            ParkingSpot? actual = await repo.GetById(99);

            // Assert
            Assert.True(actual == null);
        }
    }
}