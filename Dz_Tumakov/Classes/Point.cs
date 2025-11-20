namespace Dz_Tumakov.Classes
{
    public class Point : Figure
    {
        public Point(string color, bool visible, int x = 0, int y = 0): base(color, visible, x, y) { }

        public override void Display()
        {
            Console.WriteLine("Точка:");
            base.Display();
        }
    }

}
