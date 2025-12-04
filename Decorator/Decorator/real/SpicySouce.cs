using Decorator.Properties;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator.Decorator
{
    public class SpicySouce : DishDecorator
    {
        public SpicySouce(Dish dish) : base(dish)
        {}

        public override string GetInfo() => base.GetInfo() + ", гострий соус";
        public override double GetCost() => base.GetCost() + 20.00;
        public override void CollectImages(List<Image> images)
        {
            base.CollectImages(images);
            images.Add(Resources.souce);
        }
    }
}
