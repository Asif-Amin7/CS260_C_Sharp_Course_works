using ArcadeScoreManager.Contracts;

namespace ArcadeScoreManager.Models;

public class ArcadePlayerScore : PlayerScore
{
    private readonly IArcadeGame _game;

    public ArcadePlayerScore(string playerName, IArcadeGame game)
        : base(playerName, game.GetGameName())
    {
        _game = game;
    }

    public override void ProcessScore(int points, int bonus)
    {
        FinalScore = _game.CalculateScore(points, bonus);
    }
}