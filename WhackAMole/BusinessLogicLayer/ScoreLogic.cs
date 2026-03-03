/*
 * Christopher Zion
 * CST - 250
 * 03/2/26
 * Activity 5
 */
using System;
using System.Collections.Generic;
using System.Linq;
using WhackAMole.Models;
using WhackAMole.DataAccessLayer;

namespace WhackAMole.BusinessLogicLayer
{
    public class ScoreLogic
    {
        private ScoreDAO scoreDAO;

        public ScoreLogic()
        {
            scoreDAO = new ScoreDAO();
        }

        public void AddScore(string playerName, int score)
        {
            // Simple validation
            if (string.IsNullOrWhiteSpace(playerName))
            {
                playerName = "Anonymous";
            }
            GameScoreModel newScore = new GameScoreModel(playerName, score, DateTime.Now);
            scoreDAO.SaveScore(newScore);
        }

        public List<GameScoreModel> GetTopScores(int count)
        {
            List<GameScoreModel> allScores = scoreDAO.GetHighScores();
            return allScores.OrderByDescending(s => s.Score).Take(count).ToList();
        }
    }
}
