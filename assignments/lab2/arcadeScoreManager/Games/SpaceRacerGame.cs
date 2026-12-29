using ArcadeScoreManager.Contracts;

namespace ArcadeScoreManager.Games;

public class SpaceRacerGame : IArcadeGame
{
    public string GetGameName()
    {
        return "SpaceRacer";
    }

    public int CalculateScore(int points, int bonus)
    {
        return points + (bonus * 3);
    }
}