using Dz_Latypova.Interfaces;

namespace Dz_Latypova.Classes
{
    public class MouseTrapGame : IGame
    {
        public string Name => "Мышеловка";
        public bool Play(string teamName)
        {
            Console.WriteLine($"{teamName} играет в {Name}");
            return new Random().Next(2) == 0;
        }
    }
}
