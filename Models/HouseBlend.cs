using MyCoffee.Web.Models;

namespace MyCoffee.Web.Models
{
    public class HouseBlend : Beverage
    {
        public HouseBlend()
        {
            description = "House Blend Coffee";
        }

        public override double Cost()
        {
            return 2.50;
        }
    }
}
