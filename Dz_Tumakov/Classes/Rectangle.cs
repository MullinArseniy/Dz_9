namespace Dz_Tumakov.Classes
{
    public class Rectangle : Figure
{
    public int Width { get; private set; }
    public int Height { get; private set; }

    public Rectangle(string color, bool visible, int x, int y, int width, int height)
        : base(color, visible, x, y)
    {
        Width = width;
        Height = height;
    }

    public int Area()
    {
        return Width * Height;
    }

    public override void Display()
    {
        Console.WriteLine("Прямоугольник:");
        base.Display();
        Console.WriteLine($"Ширина: {Width}, Высота: {Height}, Площадь: {Area()}");
    }
}
}
