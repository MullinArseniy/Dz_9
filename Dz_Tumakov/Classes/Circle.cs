namespace Dz_Tumakov.Classes
{
    public class Circle : Figure
    {
        public double Radius { get; private set; }

        public Circle(string color, bool visible, int x, int y, double radius)
            : base(color, visible, x, y)
        {
            Radius = radius;
        }

        public double Area()
        {
            return Math.PI * Radius * Radius;
        }

        public override void Display()
        {
            Console.WriteLine("Окружность:");
            base.Display();
            Console.WriteLine($"Радиус: {Radius}, Площадь: {Area():F2}");
        }
    }
}
