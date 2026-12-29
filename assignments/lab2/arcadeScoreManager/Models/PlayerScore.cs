namespace ArcadeScoreManager.Models;

public abstract class PlayerScore
{
    public string PlayerName { get; }

    public string GameName { get; }

    public int FinalScore { get; protected set; }

    protected PlayerScore(string playerName, string gameName)
    {
        PlayerName = playerName;
        GameName = gameName;
    }

    public abstract void ProcessScore(int points, int bonus);
}