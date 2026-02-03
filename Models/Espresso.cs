using MyCoffee.Web.Models;

namespace MyCoffee.Web.Models
{
    public class Espresso : Beverage
    {
        public Espresso()
        {
            description = "Espresso Coffee";
        }

        public override double Cost()
        {
            return 3.50;
        }
    }
}
