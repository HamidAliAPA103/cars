using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class CarController : Controller
    {
        List<Car> _cars = new List<Car>();

        public CarController()
        {
            _cars.Add(
                new Car { Id = 1, Models = "BMW",Year=2002,Point=20,Fuel=98,OwnerName="Hamid",Passport="Germany",PassengerCount=5 }
                ); _cars.Add(
                new Car { Id = 1, Models = "BMW",Year=2002,Point=20,Fuel=98,OwnerName="Hamid",Passport="Germany",PassengerCount=5 }
                ); _cars.Add(
                new Car { Id = 1, Models = "BMW",Year=2002,Point=20,Fuel=98,OwnerName="Hamid",Passport="Germany",PassengerCount=5 }
                ); _cars.Add(
                new Car { Id = 1, Models = "BMW",Year=2002,Point=20,Fuel=98,OwnerName="Hamid",Passport="Germany",PassengerCount=5 }
                ); _cars.Add(
                new Car { Id = 1, Models = "BMW",Year=2002,Point=20,Fuel=98,OwnerName="Hamid",Passport="Germany",PassengerCount=5 }
                );
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
