using ArcadeScoreManager.Contracts;

namespace ArcadeScoreManager.Games;

public class RetroPuzzleGame : IArcadeGame
{
    public string GetGameName()
    {
        return "RetroPuzzle";
    }

    public int CalculateScore(int points, int bonus)
    {
        return points + bonus;
    }
}