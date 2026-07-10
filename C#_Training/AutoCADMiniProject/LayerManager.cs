using System;

namespace AutoCADMiniProject
{
    public class LayerManager
    {
        private Layer layer;

        public void CreateLayer(string name, string color)
        {
            layer = new Layer(); // Reference to the Layer class

            layer.Name = name;
            layer.Color = Layer.LayerColor.Red;
            layer.IsFrozen = false;
            layer.IsLocked = false;
        }

        public void ShowLayer()
        {
            if (layer == null)
            {
                Console.WriteLine("No layer has been created.");
                return;
            }

            Console.WriteLine("\n------ Layer Information ------");
            Console.WriteLine($"Name      : {layer.Name}");
            Console.WriteLine($"Color     : {layer.Color}");
            Console.WriteLine($"Frozen    : {layer.IsFrozen}");
            Console.WriteLine($"Locked    : {layer.IsLocked}");
        }

        public void FreezeLayer()
        {
            if (layer == null)
            {
                Console.WriteLine("No layer has been created.");
                return;
            }

            layer.IsFrozen = true;
        }

        public void LockLayer()
        {
            if (layer == null)
            {
                Console.WriteLine("No layer has been created.");
                return;
            }

            layer.IsLocked = true;
        }
    }
}