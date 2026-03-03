/*
 * Christopher Zion
 * CST - 250
 * 03/2/26
 * Activity 5
 */
namespace WhackAMole.PresentationLayer
{
    partial class FrmHighScore
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblYourScore = new System.Windows.Forms.Label();
            lblEnterName = new System.Windows.Forms.Label();
            txtPlayerName = new System.Windows.Forms.TextBox();
            btnSubmitScore = new System.Windows.Forms.Button();
            lstHighScores = new System.Windows.Forms.ListBox();
            lblLeaderboard = new System.Windows.Forms.Label();
            btnClose = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // lblYourScore
            // 
            lblYourScore.AutoSize = true;
            lblYourScore.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblYourScore.Location = new System.Drawing.Point(12, 9);
            lblYourScore.Name = "lblYourScore";
            lblYourScore.Size = new System.Drawing.Size(109, 21);
            lblYourScore.TabIndex = 0;
            lblYourScore.Text = "Your Score: 0";
            // 
            // lblEnterName
            // 
            lblEnterName.AutoSize = true;
            lblEnterName.Location = new System.Drawing.Point(12, 49);
            lblEnterName.Name = "lblEnterName";
            lblEnterName.Size = new System.Drawing.Size(72, 15);
            lblEnterName.TabIndex = 1;
            lblEnterName.Text = "Enter Name:";
            // 
            // txtPlayerName
            // 
            txtPlayerName.Location = new System.Drawing.Point(90, 46);
            txtPlayerName.Name = "txtPlayerName";
            txtPlayerName.Size = new System.Drawing.Size(161, 23);
            txtPlayerName.TabIndex = 2;
            // 
            // btnSubmitScore
            // 
            btnSubmitScore.Location = new System.Drawing.Point(257, 45);
            btnSubmitScore.Name = "btnSubmitScore";
            btnSubmitScore.Size = new System.Drawing.Size(75, 23);
            btnSubmitScore.TabIndex = 3;
            btnSubmitScore.Text = "Submit";
            btnSubmitScore.UseVisualStyleBackColor = true;
            btnSubmitScore.Click += new System.EventHandler(btnSubmitScore_Click);
            // 
            // lstHighScores
            // 
            lstHighScores.FormattingEnabled = true;
            lstHighScores.ItemHeight = 15;
            lstHighScores.Location = new System.Drawing.Point(12, 114);
            lstHighScores.Name = "lstHighScores";
            lstHighScores.Size = new System.Drawing.Size(320, 139);
            lstHighScores.TabIndex = 4;
            // 
            // lblLeaderboard
            // 
            lblLeaderboard.AutoSize = true;
            lblLeaderboard.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblLeaderboard.Location = new System.Drawing.Point(12, 90);
            lblLeaderboard.Name = "lblLeaderboard";
            lblLeaderboard.Size = new System.Drawing.Size(107, 21);
            lblLeaderboard.TabIndex = 5;
            lblLeaderboard.Text = "Leaderboard";
            // 
            // btnClose
            // 
            btnClose.Location = new System.Drawing.Point(131, 259);
            btnClose.Name = "btnClose";
            btnClose.Size = new System.Drawing.Size(75, 23);
            btnClose.TabIndex = 6;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += new System.EventHandler(btnClose_Click);
            // 
            // FrmHighScore
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(344, 298);
            Controls.Add(btnClose);
            Controls.Add(lblLeaderboard);
            Controls.Add(lstHighScores);
            Controls.Add(btnSubmitScore);
            Controls.Add(txtPlayerName);
            Controls.Add(lblEnterName);
            Controls.Add(lblYourScore);
            Name = "FrmHighScore";
            Text = "High Score Hall of Fame";
            ResumeLayout(false);
            PerformLayout();

        }

        private System.Windows.Forms.Label lblYourScore;
        private System.Windows.Forms.Label lblEnterName;
        private System.Windows.Forms.TextBox txtPlayerName;
        private System.Windows.Forms.Button btnSubmitScore;
        private System.Windows.Forms.ListBox lstHighScores;
        private System.Windows.Forms.Label lblLeaderboard;
        private System.Windows.Forms.Button btnClose;
    }
}
