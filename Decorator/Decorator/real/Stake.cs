using Decorator.Properties;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Decorator.Decorator
{
    public class Stake : DishDecorator
    {
        public Stake(Dish dish) : base(dish) { }
        public override string GetInfo() => base.GetInfo() + ", стейк";
        public override double GetCost() => base.GetCost() + 150.00;

        public override void CollectImages(List<Image> images)
        {
            base.CollectImages(images);
            images.Add(Resources.steak);
        }
    }
}
