using System;


abstract class Shape   
{
    public string Color { get; set; }

  
    public virtual void Draw()
    {
        Console.WriteLine("Drawing a generic shape.");
    }

  
    public abstract double GetArea();
}


class Circle : Shape
{
    public double Radius { get; set; }

    public Circle(double radius, string color)
    {
        Radius = radius;
        Color = color;
    }

   
    public override double GetArea()
    {
        return Math.PI * Radius * Radius;
    }

    
    public override void Draw()
    {
        Console.WriteLine($"Drawing a {Color} circle with radius {Radius}");
    }
}


class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }

    public Rectangle(double width, double height, string color)
    {
        Width = width;
        Height = height;
        Color = color;
    }

    
    public override double GetArea()
    {
        return Width * Height;
    }
     
    public override void Draw()
    {
        Console.WriteLine($"Drawing a {Color} rectangle of {Width}x{Height}");
    }
}

interface IResizable
{
    void Resize(double factor);   
}

class ResizableCircle : Circle, IResizable
{
    public ResizableCircle(double radius, string color) : base(radius, color) { }

    public void Resize(double factor)
    {
        Radius *= factor;
        Console.WriteLine($"Resized circle, new radius: {Radius}");
    }
}

   class Program
{
    static void Main()
    {
        Shape circle = new Circle(5, "Red");        
        Shape rect = new Rectangle(4, 6, "Blue");

        circle.Draw();   
        rect.Draw();     

        Console.WriteLine($"Circle area: {circle.GetArea()}");
        Console.WriteLine($"Rectangle area: {rect.GetArea()}");

 
        IResizable resizable = new ResizableCircle(3, "Green");
        resizable.Resize(2);
    }
}

