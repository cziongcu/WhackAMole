/*
 * Christopher Zion
 * CST - 250
 * 03/2/26
 * Activity 5
 */
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using WhackAMole.BusinessLogicLayer;
using WhackAMole.Models;

namespace WhackAMole.PresentationLayer
{
    public partial class FrmHighScore : Form
    {
        private int currentScore;
        private ScoreLogic scoreLogic;

        public FrmHighScore(int score)
        {
            InitializeComponent();
            currentScore = score;
            scoreLogic = new ScoreLogic();
            lblYourScore.Text = $"Your Score: {currentScore}";
            LoadHighScores();
        }

        private void LoadHighScores()
        {
            lstHighScores.Items.Clear();
            List<GameScoreModel> topScores = scoreLogic.GetTopScores(5);
            foreach (var s in topScores)
            {
                lstHighScores.Items.Add(s.ToString());
            }
        }

        private void btnSubmitScore_Click(object sender, EventArgs e)
        {
            string name = txtPlayerName.Text;
            scoreLogic.AddScore(name, currentScore);
            LoadHighScores();
            // Disable submit after submitting
            btnSubmitScore.Enabled = false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
