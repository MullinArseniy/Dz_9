using Dz_Tumakov.Interfaces;

namespace Dz_Tumakov.Classes
{
    public abstract class Figure : IShapeActions
    {
        protected string color;
        protected bool visible;
        protected int x;
        protected int y;

        public Figure(string color, bool visible, int x = 0, int y = 0)
        {
            this.color = color;
            this.visible = visible;
            this.x = x;
            this.y = y;
        }

        public void MoveHorizontal(int dx) { x += dx; }
        public void MoveVertical(int dy) { y += dy; }
        public void ChangeColor(string newColor) { color = newColor; }
        public bool IsVisible() { return visible; }
        public void SetVisibility(bool visibility) { visible = visibility; }

        // Метод вывода состояния
        public virtual void Display()
        {
            Console.WriteLine($"Цвет: {color}, Видимость: {visible}, Координаты: ({x}, {y})");
        }
    }
}
