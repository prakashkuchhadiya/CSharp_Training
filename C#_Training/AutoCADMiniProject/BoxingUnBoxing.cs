using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoCADMiniProject
{
    internal class BoxingUnBoxing
    {
        public void BoxingUnboxingDemo()
        {
            // Boxing
            int layerId = 101;
            object obj = layerId;

            Console.WriteLine($"Boxed Value : {obj}");

            // Unboxing
            int id = (int)obj;

            Console.WriteLine($"Unboxed Value : {id}");
        }
    }
}
