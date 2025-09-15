

Console.WriteLine("Nomi bozingar:");
string name = Console.ReadLine();
Console.WriteLine("Raqami bozingar:");
int number = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Makoni bozingar:");
string position = Console.ReadLine();
Console.WriteLine("Komandai bozingar:");
string team = Console.ReadLine();
Player player = new Player
{
    Name = name,
    Number = number,
    Position = position,
    Team = team
};
player.GetInfo();
player.ScoreGoal();
player.AssistGoal();