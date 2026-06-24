using System;

class RevitElement
{
    public string Name;
    public string Category;

    public RevitElement(string name, string category)
    {
        Name = name;
        Category = category;
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Element: {Name}, Category: {Category}");
    }
}

// Derived class for Walls
class Wall : RevitElement
{
    public double Thickness;

    public Wall(string name, double thickness)
        : base(name, "Wall")
    {
        Thickness = thickness;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Wall Thickness: {Thickness} meters");
    }
}

// Derived class for Doors
class Door : RevitElement
{
    public double Width { get; set; }

    public Door(string name, double width)
        : base(name, "Door")
    {
        Width = width;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Door Width: {Width} meters");
    }
}
