using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Phase2Day3
{
    internal class AreaCalculator
    {
        public int RectangleArea(int length, int width)
        {
            return length * width;
        }

        public double CircleArea(double radius)
        {
            return Math.PI * radius * radius;
        }

        public int TriangleArea(int baseLength, int height)
        {
            return (baseLength * height) / 2;
        }
    }
}
