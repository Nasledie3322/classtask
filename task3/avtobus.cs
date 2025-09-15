class Player
{
    public string Name;
    public int Number;
    public string Position;
    public string Team;

    public void ScoreGoal()
    {
        Console.WriteLine($"{Name} Has scored a goal!");
    }
    public void AssistGoal()
    {
        Console.WriteLine($"{Name} Has assisted a goal!");
    }
    public void GetInfo()
    {
        Console.WriteLine($"Bozingar: Nome: {Name}, Raqam: {Number}, Position: {Position}, Komanda: {Team}");
    }
}