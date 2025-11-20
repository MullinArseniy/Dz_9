namespace Dz_Latypova.Classes
{
    public class Team
    {
        public string Name { get; }
        public int MemberCount { get; }
        public int Wins { get; set; }
        public int Losses { get; set; }

        public Team(string name, int members)
        {
            Name = name;
            MemberCount = members;
            Wins = 0;
            Losses = 0;
        }
    }
}
