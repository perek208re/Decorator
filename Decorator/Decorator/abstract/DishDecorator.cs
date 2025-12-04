using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator.Decorator
{
    public class DishDecorator : Dish
    {
        protected Dish dish;
        public DishDecorator(Dish dish)
        {
            this.dish = dish;
        }

        public override string GetInfo() => dish.GetInfo();
        public override double GetCost() => dish.GetCost();
        public override void CollectImages(List<Image> images) => dish.CollectImages(images);
    }
}
