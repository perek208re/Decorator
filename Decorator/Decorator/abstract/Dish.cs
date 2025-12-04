using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator.Decorator
{
    public abstract class Dish
    {
        public abstract string GetInfo();
        public abstract double GetCost();
        public abstract void CollectImages(List<Image> images);
    }
}
