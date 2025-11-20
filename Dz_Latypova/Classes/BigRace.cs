using Dz_Latypova.Interfaces;

namespace Dz_Latypova.Classes
{
    public class BigRace
    {
        private List<IGame> games;
        private List<Team> teams;

        public BigRace(List<IGame> gamesList, List<Team> teamsList)
        {
            games = gamesList;
            teams = teamsList;
        }

        public void Start()
        {
            var rnd = new Random();
            foreach (var team in teams)
            {
                Console.WriteLine($"Команда {team.Name} начинает игру:");
                foreach (var game in games)
                {
                    bool win = game.Play(team.Name);
                    if (win)
                    {
                        team.Wins++;
                        Console.WriteLine($"{team.Name} победила в игре {game.Name}!");
                    }
                    else
                    {
                        team.Losses++;
                        Console.WriteLine($"{team.Name} проиграла в игре {game.Name}.");
                    }
                }
                Console.WriteLine();
            }

            // Определение главного победителя по общему числу побед
            Team winner = null;
            int maxWins = -1;
            foreach (var team in teams)
            {
                Console.WriteLine($"Команда {team.Name}: Побед {team.Wins}, Поражений {team.Losses}");
                if (team.Wins > maxWins)
                {
                    maxWins = team.Wins;
                    winner = team;
                }
            }

            Console.WriteLine();
            Console.WriteLine($"Главный победитель: {winner.Name} с {winner.Wins} победами!");
        }
    }
}
