using MyCoffee.Web.Models;

namespace MyCoffee.Web.Models
{
    public class Decaf : Beverage
    {
        public Decaf()
        {
            Description = "Decaf Coffee";
        }

        public override double Cost()
        {
            return 2.75;
        }
    }
}
