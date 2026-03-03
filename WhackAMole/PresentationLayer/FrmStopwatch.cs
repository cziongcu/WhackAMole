/*
 * Christopher Zion
 * CST - 250
 * 03/2/26
 * Activity 5
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace WhackAMole.PresentationLayer
{
    public partial class FrmStopwatch : Form
    {
        // Class level variable to hold the timers time
        TimeSpan timeElapsed = new TimeSpan();
        Random random = new Random();
        int score = 0;
        int timeLimitSeconds = 30; // Challenge: End game

        public FrmStopwatch()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Click Event Handler for btnStart
        /// Starts the timer
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnStartClickEH(object sender, EventArgs e)
        {
            // Start the timer
            tmrStopwatch.Start();
        }

        /// <summary>
        /// Click Event Handler for btnStop
        /// Stops the timer
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnStopClickEH(object sender, EventArgs e)
        {
            // Stop the timer
            tmrStopwatch.Stop();
        }

        /// <summary>
        /// Click Event Handler for btnReset
        /// Reset the timer and related variables
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnResetClickEH(object sender, EventArgs e)
        {
            // Stop the timer
            tmrStopwatch.Stop();
            // Reset elapsed time
            timeElapsed = new TimeSpan();
            // Show the reset time on the label
            lblTimeElapsed.Text = timeElapsed.ToString();
            
            // Reset score and UI
            score = 0;
            lblScore.Text = "Score: 0";
            btnTarget.Visible = false;
            btnDecoy.Visible = false;
            tmrStopwatch.Interval = 1000;
        }

        /// <summary>
        /// Tick Event Handler for tmrStopwatch
        /// Updates the timeElapsed variable and the label
        /// Moves btnTarget every three seconds
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TmrStopwatchTickEH(object sender, EventArgs e)
        {
            // Get the interval from tmrStopwatch
            int interval = tmrStopwatch.Interval;
            // Add the timers interval to timeElapsed
            timeElapsed = timeElapsed.Add(TimeSpan.FromMilliseconds(interval));
            // Show the elapsed time on the label
            lblTimeElapsed.Text = timeElapsed.ToString();

            // Check if game is over (Challenge: End the Game)
            if (timeElapsed.TotalSeconds >= timeLimitSeconds)
            {
                tmrStopwatch.Stop();
                MessageBox.Show($"Game Over! Your score: {score}");
                // Handle high score
                FrmHighScore highscoreForm = new FrmHighScore(score);
                highscoreForm.ShowDialog();
                BtnResetClickEH(null, null);
                return;
            }

            // Check if it is time to move the target button
            // The PDF shows every 3 seconds, but since interval might change (Increasing Difficulty),
            // let's do every 3 seconds or just every tick. The PDF uses timeElapsed.Seconds % 3 == 0.
            if (timeElapsed.Seconds % 3 == 0)
            {
                MoveTargetButton();
                MoveDecoyButton(); // Challenge: Decoy
            }
        } // End of TmrStopwatchTickEH

        private void MoveTargetButton()
        {
            // Select a new location for the top of btnTarget
            // Randomly generate a location for the top of the button
            // between 0 and the form height minus the button height
            btnTarget.Top = random.Next(0, this.Height - btnTarget.Height);
            // Select a new location for the left side of btnTarget
            btnTarget.Left = random.Next(0, this.Width - btnTarget.Width);
            // Get random numbers for the RGB color for the button
            btnTarget.BackColor = Color.FromArgb(random.Next(0, 256), random.Next(0, 256), random.Next(0, 256));
            // Set the target to be visible
            btnTarget.Visible = true;
        }

        private void MoveDecoyButton()
        {
            // 50% chance to show decoy
            if (random.Next(0, 2) == 0)
            {
                btnDecoy.Top = random.Next(0, this.Height - btnDecoy.Height);
                btnDecoy.Left = random.Next(0, this.Width - btnDecoy.Width);
                btnDecoy.Visible = true;
            }
            else
            {
                btnDecoy.Visible = false;
            }
        }

        /// <summary>
        /// Click Event Handler for btnTarget to hide the target
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnTargetClickEH(object sender, EventArgs e)
        {
            // Hide the target
            btnTarget.Visible = false;
            
            // Challenge: Score
            score++;
            lblScore.Text = $"Score: {score}";
            
            // Challenge: Increasing Difficulty
            if (score % 5 == 0 && tmrStopwatch.Interval > 200)
            {
                tmrStopwatch.Interval -= 100; // Timer ticks faster
            }
            
            // Immediately move target to new spot to make it fun, or wait for next tick
            MoveTargetButton();
            MoveDecoyButton();
        }

        // Challenge: Penalty Click
        private void FrmStopwatch_Click(object sender, EventArgs e)
        {
            if (tmrStopwatch.Enabled)
            {
                score--;
                lblScore.Text = $"Score: {score}";
            }
        }

        // Challenge: Decoy Click
        private void BtnDecoyClickEH(object sender, EventArgs e)
        {
            btnDecoy.Visible = false;
            score -= 3; // Penalty for hitting decoy
            lblScore.Text = $"Score: {score}";
        }

        // Feature 7: Account for Form Resize
        private void FrmStopwatch_Resize(object sender, EventArgs e)
        {
            // Keep controls near top left
            lblTimeElapsed.Top = 10;
            lblTimeElapsed.Left = 10;
            
            lblScore.Top = 10;
            lblScore.Left = 150;

            btnStart.Top = this.ClientSize.Height - btnStart.Height - 10;
            btnStart.Left = 10;
            
            btnStop.Top = this.ClientSize.Height - btnStop.Height - 10;
            btnStop.Left = btnStart.Left + btnStart.Width + 10;
            
            btnReset.Top = this.ClientSize.Height - btnReset.Height - 10;
            btnReset.Left = btnStop.Left + btnStop.Width + 10;

            // Ensure target and decoy stay within bounds if resized
            if (btnTarget.Top > this.ClientSize.Height - btnTarget.Height) btnTarget.Top = 0;
            if (btnTarget.Left > this.ClientSize.Width - btnTarget.Width) btnTarget.Left = 0;

            if (btnDecoy.Top > this.ClientSize.Height - btnDecoy.Height) btnDecoy.Top = 0;
            if (btnDecoy.Left > this.ClientSize.Width - btnDecoy.Width) btnDecoy.Left = 0;
        }
    }
}
