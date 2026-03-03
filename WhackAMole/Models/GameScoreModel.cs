/*
 * Christopher Zion
 * CST - 250
 * 03/2/26
 * Activity 5
 */
using System;

namespace WhackAMole.Models
{
    public class GameScoreModel
    {
        public string PlayerName { get; set; }
        public int Score { get; set; }
        public DateTime DateAchieved { get; set; }

        public GameScoreModel() { }

        public GameScoreModel(string playerName, int score, DateTime dateAchieved)
        {
            PlayerName = playerName;
            Score = score;
            DateAchieved = dateAchieved;
        }

        public override string ToString()
        {
            return $"{PlayerName} - {Score} ({DateAchieved.ToShortDateString()})";
        }
    }
}
