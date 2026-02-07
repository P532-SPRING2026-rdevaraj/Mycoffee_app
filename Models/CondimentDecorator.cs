namespace MyCoffee.Web.Models
{
    // Abstract Decorator
    public abstract class CondimentDecorator : Beverage
    {
        protected Beverage beverage;

        protected CondimentDecorator(Beverage beverage)
        {
            this.beverage = beverage;
        }

        public override abstract string GetDescription();
    }
}
