using api.Repositories;
using api.Models;
using api.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace api_xunit
{
    public class CarRepositoryTest
    {
        [Fact]
        public async Task GetAll_WithTestData_ReturnsAllCars()
        {
            // Arrange
            ICarRepository repo = new CarRepository(includeData: true);

            // Act
            IEnumerable<Car> actual = (await repo.GetAll()).ToList();

            // Assert
            Assert.Equal(5, actual.Count());
        }

        [Fact]
        public async Task Add_AddCarTest_ReturnsAddedCar()
        {
            // Arrange
            ICarRepository repo = new CarRepository();
            Car car = new Car { Id = 1, LicensePlate = "TEST123" };


            // Act
            Car? actual = await repo.Add(car);

            // Assert
            Assert.NotNull(actual);
            Assert.Equal(car, actual);
        }

        [Fact]
        public async Task GetById_GetCarById_ReturnsCorrectCar()
        {
            // Arrange
            ICarRepository repo = new CarRepository(includeData: false);
            Car car = new Car { Id = 1, LicensePlate = "TEST123" };
            await repo.Add(car);

            // Act
            Car? actual = await repo.GetById(1);

            // Assert
            Assert.NotNull(actual);
            Assert.Equal(car, actual);
        }


        [Fact]
        public async Task Update_UpdateTimeDeparted()
        {
            // Arrange
            ICarRepository repo = new CarRepository();
            Car coolCar = new Car { Id = 1, LicensePlate = "TEST123" };
            repo.Add(coolCar);

            //    // Act
            //    DateTime beforeUpdate = DateTime.Now;

            //    repo.UpdateTimeDeparted(1, beforeUpdate);

            //    DateTime afterUpdate = DateTime.Now;

            Car? actual = await repo.GetById(1);

            //    // Assert
            //    Assert.NotNull(actual);

            //    Assert.InRange(
            //        actual.TimeDeparted.Value,
            //        beforeUpdate,
            //        afterUpdate
            //    );
            //}
        }

        [Fact]
        public async Task GetCarByLicensePlate_ReturnsCorrectCar()
        {
            // Arrange
            ICarRepository repo = new CarRepository();
            Car dumbCar = new Car { Id = 1, LicensePlate = "TEST123" };
            await repo.Add(dumbCar);

            // Act
            Car? actual = await repo.GetCarByLicensePlate("TEST123");

            // Assert
            Assert.NotNull(actual);
            Assert.Equal(dumbCar, actual);
        }
    }
}
