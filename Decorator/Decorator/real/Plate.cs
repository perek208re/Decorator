using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator.Decorator.real
{
    public class Plate : Dish
    {
        public override string GetInfo()
        {
            return "Тарілка";
        }
        public override double GetCost()
        {
            return 0;
        }

        public override void CollectImages(List<Image> images)
        {

            images.Add(Properties.Resources.plate);
        }
    }
}
