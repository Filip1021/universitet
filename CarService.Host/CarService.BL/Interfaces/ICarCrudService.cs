using CarService.Models.Dto;

namespace CarService.BL.Interfaces
{
    /// <summary>
    /// Service interface for Car CRUD operations
    /// </summary>
    public interface ICarCrudService
    {
        /// <summary>
        /// Add a new car to the database
        /// </summary>
        void AddCar(Car car);

        /// <summary>
        /// Delete a car by its ID
        /// </summary>
        void DeleteCar(Guid id);

        /// <summary>
        /// Get all cars from the database
        /// </summary>
        List<Car> GetAllCars();

        /// <summary>
        /// Get a car by its ID
        /// </summary>
        Car? GetById(Guid id);
    }
}
