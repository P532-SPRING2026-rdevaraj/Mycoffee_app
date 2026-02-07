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

        // GET: Show condiment selection
        [HttpGet]
        public IActionResult Order(string type)
        {
            Beverage beverage = CreateBeverage(type);

            if (beverage == null)
                return RedirectToAction("Index");

            return View(beverage);
        }

        // POST: Apply decorators
        [HttpPost]
        public IActionResult Order(string type, List<string> condiments)
        {
            Beverage beverage = CreateBeverage(type);

            if (beverage == null)
                return RedirectToAction("Index");

            if (condiments != null)
            {
                foreach (var condiment in condiments)
                {
                    switch (condiment)
                    {
                        case "Milk":
                            beverage = new Milk(beverage);
                            break;
                        case "Mocha":
                            beverage = new Mocha(beverage);
                            break;
                        case "Whip":
                            beverage = new Whip(beverage);
                            break;
                    }
                }
            }

            return View("Summary", beverage);
        }

        // Helper method
        private Beverage CreateBeverage(string type)
        {
            return type switch
            {
                "HouseBlend" => new HouseBlend(),
                "DarkRoast" => new DarkRoast(),
                "Decaf" => new Decaf(),
                "Espresso" => new Espresso(),
                _ => null
            };
        }
    }
}
