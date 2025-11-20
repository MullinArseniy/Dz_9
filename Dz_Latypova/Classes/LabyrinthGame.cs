using Dz_Latypova.Interfaces;

namespace Dz_Latypova.Classes
{
    public class LabyrinthGame : IGame
    {
        public string Name => "Лабиринт";
        public bool Play(string teamName)
        {
            Console.WriteLine($"{teamName} играет в {Name}");
            return new Random().Next(2) == 0;
        }
    }
}
