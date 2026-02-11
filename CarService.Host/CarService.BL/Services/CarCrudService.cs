using CarService.BL.Interfaces;
using CarService.DL.Interfaces;
using CarService.Models.Dto;

namespace CarService.BL.Services
{
    /// <summary>
    /// Handles CRUD operations for cars
    /// </summary>
    internal class CarCrudService : ICarCrudService
    {
        private readonly ICarRepository _carRepository;

        public CarCrudService(ICarRepository carRepository)
        {
            _carRepository = carRepository;
        }

        /// <summary>
        /// Adds a new car to the repository. Generates a new ID if not provided.
        /// </summary>
        public void AddCar(Car car)
        {
            if (car == null) return;

            if (car?.Id == null || car.Id == Guid.Empty)
            {
                car!.Id = Guid.NewGuid();
            }

            _carRepository.AddCar(car);
        }

        /// <summary>
        /// Deletes a car by its ID from the repository.
        /// </summary>
        public void DeleteCar(Guid id)
        {
            _carRepository.DeleteCar(id);
        }

        /// <summary>
        /// Retrieves all cars from the repository.
        /// </summary>
        public List<Car> GetAllCars()
        {
            return _carRepository.GetAllCars();
        }

        /// <summary>
        /// Retrieves a car by its ID from the repository.
        /// </summary>
        public Car? GetById(Guid id)
        {
            return _carRepository.GetById(id);
        }
    }
}
