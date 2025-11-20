namespace Dz_Latypova.Interfaces
{
    public interface IGame
    {
        bool Play(string teamName); // Возвращает true при победе, false - при поражении
        string Name { get; }
    }
}
