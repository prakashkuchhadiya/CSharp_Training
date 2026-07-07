using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoCADMiniProject
{
    internal class Layer
    {
        public string Name { get; set; }

        public string Color { get; set; }

        public bool IsFrozen { get; set; }

        public bool IsLocked { get; set; }
    }
}
