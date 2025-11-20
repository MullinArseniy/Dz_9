namespace Dz_Tumakov.Interfaces
{
    public interface IShapeActions
    {
        void MoveHorizontal(int dx);
        void MoveVertical(int dy);
        void ChangeColor(string newColor);
        bool IsVisible();
    }
}
