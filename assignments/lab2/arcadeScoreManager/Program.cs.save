//the project file contain other .cs file too. I didn't make a single .cs . 
//every class has their own .cs file and imported in the main Program .cs  file as shown below. 
// i used that project based console app structure beacuse i want to upload the whole project on git-hub 
//project file structure was learned from official microsoft site https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/program-structure/
using ArcadeScoreManager.Games;
using System;
using System.IO;
using ArcadeScoreManager.Contracts; 
using ArcadeScoreManager.Models;

namespace ArcadeScoreManager
{
    class Program
    {
        static void Main()
        {
            // This array hold a maximum 20 scores.
            PlayerScore[] allScores = new PlayerScore[20];
            int count = 0;

            if (!File.Exists("raw_scores.txt"))
            {
                Console.WriteLine("raw_scores.txt was not found.");
                return;
            }

            //StreamReader object read the raw tex from the raw_scores.txt file which is under the project file
            using (StreamReader reader = new StreamReader("raw_scores.txt"))
            {
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    if (line.Trim() == "")
                    {
                        continue;
                    }

                    string[] parts = line.Split(',');

                    if (parts.Length != 4)
                    {
                        Console.WriteLine("Skipping invalid line: " + line);
                        continue;
                    }

                    string playerName = parts[0].Trim();
                    string gameType = parts[1].Trim();

                    int points;
                    int bonus;

                    bool pointsAreValid = int.TryParse(parts[2].Trim(), out points);
                    bool bonusIsValid = int.TryParse(parts[3].Trim(), out bonus);

                    if (playerName == "" || !pointsAreValid || !bonusIsValid)
                    {
                        Console.WriteLine("Skipping invalid line: " + line);
                        continue;
                    }

                    // Creating the game object.
                    IArcadeGame game;

                    if (gameType == "DragonSlayer")
                    {
                        game = new DragonSlayerGame();
                    }
                    else if (gameType == "SpaceRacer")
                    {
                        game = new SpaceRacerGame();
                    }
                    else if (gameType == "RetroPuzzle")
                    {
                        game = new RetroPuzzleGame();
                    }
                    else
                    {
                        Console.WriteLine("Skipping unknown game: " + gameType);
                        continue;
                    }

                    if (count == allScores.Length)
                    {
                        Console.WriteLine("The score array is full.");
                        break;
                    }

                    ArcadePlayerScore playerScore =
                        new ArcadePlayerScore(playerName, game);

                    playerScore.ProcessScore(points, bonus);

                    allScores[count] = playerScore;
                    count++;
                }
            }

            // sorting the score highest score first 
            for (int i = 0; i < count - 1; i++)
            {
                for (int j = i + 1; j < count; j++)
                {
                    if (allScores[j].FinalScore > allScores[i].FinalScore)
                    {
                        PlayerScore temp = allScores[i];
                        allScores[i] = allScores[j];
                        allScores[j] = temp;
                    }
                }
            }

            // using StreamWriter object to write the processed_leaderboard.txt file 
            using (StreamWriter writer =
                   new StreamWriter("processed_leaderboard.txt"))
            {
                for (int i = 0; i < count; i++)
                {
                    writer.WriteLine(
                        allScores[i].PlayerName + "," +
                        allScores[i].GameName + "," +
                        allScores[i].FinalScore);
                }
            }

            Console.WriteLine("*** THE POLYMORPHIC ARCADE LEADERBOARD ***");

            // using foreach loop to show the outputs
            int numberPrinted = 0;

            foreach (PlayerScore score in allScores)
            {
                if (numberPrinted == count)
                {
                    break;
                }

                Console.WriteLine(
                    score.PlayerName + " (" +
                    score.GameName + "): " +
                    score.FinalScore);

                numberPrinted++;
            }
        }
    }
}
