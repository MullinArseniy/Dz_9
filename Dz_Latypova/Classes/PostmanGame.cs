using Dz_Latypova.Interfaces;

namespace Dz_Latypova.Classes
{
    public class PostmanGame : IGame
    {
        public string Name => "Почтальоны";
        public bool Play(string teamName)
        {
            Console.WriteLine($"{teamName} играет в {Name}");
            return new Random().Next(2) == 0;
        }
    }
}
