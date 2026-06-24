using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Phase2Day3.Class_Folder
{
    internal class Circle
    {
        /*Circle Model

        Class: Circle
        Property: Radius
        Method: GetCircumference() */

        public double radius;
        public double GetCircumference()
        {
            return 2 * Math.PI * radius;
        }
    }
}
