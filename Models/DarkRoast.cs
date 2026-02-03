using MyCoffee.Web.Models;

namespace MyCoffee.Web.Models
{
    public class DarkRoast : Beverage
    {
        public DarkRoast()
        {
            description = "Dark Roast Coffee";
        }

        public override double Cost()
        {
            return 3.00;
        }
    }
}
