using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class CarController : Controller
    {
        List<Car> _cars = new List<Car>();

        public CarController()
        {
            _cars.Add(new Car { Id = 1, Models = "BMW", Year = 2002, Point = 20, Fuel = 98, OwnerName = "Hamid", Passport = "Almaniya", PassengerCount = 5 });
            _cars.Add(new Car { Id = 2, Models = "Mercedes", Year = 2015, Point = 35, Fuel = 75, OwnerName = "Aynur", Passport = "Avstriya", PassengerCount = 4 });
            _cars.Add(new Car { Id = 3, Models = "Toyota", Year = 2018, Point = 50, Fuel = 60, OwnerName = "Nigar", Passport = "Yaponiya", PassengerCount = 7 });
            _cars.Add(new Car { Id = 4, Models = "Audi", Year = 2020, Point = 80, Fuel = 45, OwnerName = "Elçin", Passport = "Almaniya", PassengerCount = 5 });
            _cars.Add(new Car { Id = 5, Models = "Tesla", Year = 2023, Point = 95, Fuel = 0, OwnerName = "Sabina", Passport = "ABŞ", PassengerCount = 5 });
        }
        public IActionResult Index()
        {
            return View(_cars.ToList());
        }
    }
}
