using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoCADMiniProject
{
    internal class Layer
    {
        public string Name { get; set; } // reference type

        public enum LayerColor
        {
            Red,
            Green,
            Blue,
            Yellow,
            White,
            Black
        }

        public LayerColor Color { get; set; }
        public Position Origin { get; set; }

        public bool IsFrozen { get; set; } // value type

        public bool IsLocked { get; set; } // value type
    }
}
