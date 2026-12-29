using ArcadeScoreManager.Contracts;

namespace ArcadeScoreManager.Games;

public class DragonSlayerGame : IArcadeGame
{
    public string GetGameName()
    {
        return "DragonSlayer";
    }

    public int CalculateScore(int points, int bonus)
    {
        return (points * 2) + bonus;
    }
}