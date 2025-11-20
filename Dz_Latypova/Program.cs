using Dz_Latypova.Classes;
using Dz_Latypova.Interfaces;

class Program
{
    static void Main()
    {
        var games = new List<IGame> {
            new BeachGame(),
            new MouseTrapGame(),
            new SeaGame(),
            new FishingGame(),
            new PostmanGame(),
            new HillGame(),
            new LabyrinthGame()
        };

        var teams = new List<Team> {
            new Team("Россия", 15),
            new Team("Франция", 15),
            new Team("Китай", 15),
            new Team("Казахстан", 15)
        };

        var bigRace = new BigRace(games, teams);
        bigRace.Start();
    }
}












