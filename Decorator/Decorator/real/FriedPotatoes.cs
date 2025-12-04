using Decorator.Properties;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator.Decorator.real
{
    public class FriedPotatoes : DishDecorator
    {
        public FriedPotatoes(Dish dish) : base(dish) { }

        public override string GetInfo() => base.GetInfo() + ", картопля";
        public override double GetCost() => base.GetCost() + 45.00;
        public override void CollectImages(List<Image> images)
        {
            base.CollectImages(images);
            images.Add(Resources.potato);
        }

    }
}
