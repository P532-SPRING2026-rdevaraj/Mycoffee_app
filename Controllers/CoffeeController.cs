using Microsoft.AspNetCore.Mvc;
using MyCoffee.Web.Models;
using System.Collections.Generic;

namespace MyCoffee.Web.Controllers
{
    public class CoffeeController : Controller
    {
        public IActionResult Index()
        {
            var coffees = new List<Beverage>
            {
                new HouseBlend(),
                new DarkRoast(),
                new Decaf(),
                new Espresso()
            };

            return View(coffees);
        }

        public IActionResult Order(string type)
        {
            Beverage beverage = type switch
            {
                "HouseBlend" => new HouseBlend(),
                "DarkRoast" => new DarkRoast(),
                "Decaf" => new Decaf(),
                "Espresso" => new Espresso(),
                _ => null
            };

            if (beverage == null)
                return RedirectToAction("Index");

            return View(beverage);
        }
    }
}
