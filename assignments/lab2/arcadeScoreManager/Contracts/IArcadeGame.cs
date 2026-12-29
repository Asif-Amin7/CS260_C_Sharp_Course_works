namespace ArcadeScoreManager.Contracts;

public interface IArcadeGame
{
    string GetGameName();

    int CalculateScore(int points, int bonus);
}