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
        public void GetAll_WithTestData_ReturnsAllCars()
        {
            // Arrange
            ICarRepository repo = new CarRepository(includeData: true);

            // Act
            IEnumerable<Car> actual = repo.GetAll().ToList();

            // Assert
            Assert.Equal(5, actual.Count());
        }

        [Fact]
        public void Add_AddCarTest_ReturnsAddedCar()
        {
            // Arrange
            ICarRepository repo = new CarRepository();
            Car car = new Car { Id = 1, LicensePlate = "TEST123" };


            // Act
            Car? actual = repo.Add(car.LicensePlate);

            // Assert
            Assert.NotNull(actual);
            Assert.Equal(car, actual);
        }

        [Fact]
        public void GetById_GetCarById_ReturnsCorrectCar()
        {
            // Arrange
            ICarRepository repo = new CarRepository();
            Car car = new Car { Id = 1, LicensePlate = "TEST123" };
            repo.Add(car.LicensePlate);

            // Act
            Car? actual = repo.GetById(1);

            // Assert
            Assert.NotNull(actual);
            Assert.Equal(car, actual);
        }

        
        //[Fact]
        //public void Update_UpdateTimeDeparted()
        //{
        //    // Arrange
        //    ICarRepository repo = new CarRepository();
        //    Car coolCar = new Car { Id = 1, LicensePlate = "TEST123" };
        //    repo.Add(coolCar);

        //    // Act
        //    DateTime beforeUpdate = DateTime.Now;

        //    repo.UpdateTimeDeparted(1, beforeUpdate);

        //    DateTime afterUpdate = DateTime.Now;

        //    Car? actual = repo.GetById(1);

        //    // Assert
        //    Assert.NotNull(actual);

        //    Assert.InRange(
        //        actual.TimeDeparted.Value,
        //        beforeUpdate,
        //        afterUpdate
        //    );
        //}

        [Fact]
        public void GetCarByLicensePlate_ReturnsCorrectCar()
        {
            // Arrange
            ICarRepository repo = new CarRepository();
            Car dumbCar = new Car { Id = 1, LicensePlate = "TEST123" };
            repo.Add(dumbCar.LicensePlate);

            // Act
            Car? actual = repo.GetCarByLicensePlate("TEST123");

            // Assert
            Assert.NotNull(actual);
            Assert.Equal(dumbCar, actual);
        }
    }
}
