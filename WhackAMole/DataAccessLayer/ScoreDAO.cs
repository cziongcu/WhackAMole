/*
 * Christopher Zion
 * CST - 250
 * 03/2/26
 * Activity 5
 */
using System;
using System.Collections.Generic;
using System.IO;
using WhackAMole.Models;

namespace WhackAMole.DataAccessLayer
{
    public class ScoreDAO
    {
        private string filePath = "highscores.txt";

        public void SaveScore(GameScoreModel score)
        {
            try
            {
                using (StreamWriter sw = File.AppendText(filePath))
                {
                    sw.WriteLine($"{score.PlayerName},{score.Score},{score.DateAchieved.ToString("O")}");
                }
            }
            catch (Exception ex)
            {
                // Simple console log for now
                Console.WriteLine("Error saving score: " + ex.Message);
            }
        }

        public List<GameScoreModel> GetHighScores()
        {
            List<GameScoreModel> scores = new List<GameScoreModel>();
            if (!File.Exists(filePath))
            {
                return scores;
            }

            try
            {
                string[] lines = File.ReadAllLines(filePath);
                foreach (string line in lines)
                {
                    string[] parts = line.Split(',');
                    if (parts.Length == 3)
                    {
                        string name = parts[0];
                        if (int.TryParse(parts[1], out int score) && DateTime.TryParse(parts[2], out DateTime date))
                        {
                            scores.Add(new GameScoreModel(name, score, date));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading scores: " + ex.Message);
            }

            return scores;
        }
    }
}
