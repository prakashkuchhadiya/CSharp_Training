using System;
using System.Xml.Linq;

namespace Practice
{
    public class RevitElement
    {

        public virtual void Draw()      // Override
        {
            Console.WriteLine($"Drawing generic element.");
        }
        public void Draw(int scale) // overloading
        {
            Console.WriteLine($"Drawing at scale 1:{scale}");
        }
    }

    class Wall : RevitElement
    {
        public override void Draw()
        {
            Console.WriteLine($"Drawing Walls.");
        }
    }
}
