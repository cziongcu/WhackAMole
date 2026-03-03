/*
 * Christopher Zion
 * CST - 250
 * 03/2/26
 * Activity 5
 */
namespace WhackAMole.PresentationLayer
{
    partial class FrmStopwatch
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
            components = new System.ComponentModel.Container();
            btnStart = new System.Windows.Forms.Button();
            btnStop = new System.Windows.Forms.Button();
            btnReset = new System.Windows.Forms.Button();
            lblTimeElapsed = new System.Windows.Forms.Label();
            tmrStopwatch = new System.Windows.Forms.Timer(components);
            btnTarget = new System.Windows.Forms.Button();
            lblScore = new System.Windows.Forms.Label();
            btnDecoy = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // btnStart
            // 
            btnStart.Location = new System.Drawing.Point(12, 404);
            btnStart.Name = "btnStart";
            btnStart.Size = new System.Drawing.Size(75, 23);
            btnStart.TabIndex = 0;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += new System.EventHandler(BtnStartClickEH);
            // 
            // btnStop
            // 
            btnStop.Location = new System.Drawing.Point(93, 404);
            btnStop.Name = "btnStop";
            btnStop.Size = new System.Drawing.Size(75, 23);
            btnStop.TabIndex = 1;
            btnStop.Text = "Stop";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += new System.EventHandler(BtnStopClickEH);
            // 
            // btnReset
            // 
            btnReset.Location = new System.Drawing.Point(174, 404);
            btnReset.Name = "btnReset";
            btnReset.Size = new System.Drawing.Size(75, 23);
            btnReset.TabIndex = 2;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += new System.EventHandler(BtnResetClickEH);
            // 
            // lblTimeElapsed
            // 
            lblTimeElapsed.AutoSize = true;
            lblTimeElapsed.Location = new System.Drawing.Point(12, 9);
            lblTimeElapsed.Name = "lblTimeElapsed";
            lblTimeElapsed.Size = new System.Drawing.Size(49, 15);
            lblTimeElapsed.TabIndex = 3;
            lblTimeElapsed.Text = "00:00:00";
            // 
            // tmrStopwatch
            // 
            tmrStopwatch.Tick += new System.EventHandler(TmrStopwatchTickEH);
            // 
            // btnTarget
            // 
            btnTarget.Location = new System.Drawing.Point(126, 137);
            btnTarget.Name = "btnTarget";
            btnTarget.Size = new System.Drawing.Size(75, 23);
            btnTarget.TabIndex = 4;
            btnTarget.Text = "Target";
            btnTarget.UseVisualStyleBackColor = true;
            btnTarget.Visible = false;
            btnTarget.Click += new System.EventHandler(BtnTargetClickEH);
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Location = new System.Drawing.Point(111, 9);
            lblScore.Name = "lblScore";
            lblScore.Size = new System.Drawing.Size(48, 15);
            lblScore.TabIndex = 5;
            lblScore.Text = "Score: 0";
            // 
            // btnDecoy
            // 
            btnDecoy.Location = new System.Drawing.Point(312, 137);
            btnDecoy.Name = "btnDecoy";
            btnDecoy.Size = new System.Drawing.Size(75, 23);
            btnDecoy.TabIndex = 6;
            btnDecoy.Text = "Decoy";
            btnDecoy.UseVisualStyleBackColor = true;
            btnDecoy.Visible = false;
            btnDecoy.BackColor = System.Drawing.Color.Red;
            btnDecoy.Click += new System.EventHandler(BtnDecoyClickEH);
            // 
            // FrmStopwatch
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(800, 450);
            Controls.Add(btnDecoy);
            Controls.Add(lblScore);
            Controls.Add(btnTarget);
            Controls.Add(lblTimeElapsed);
            Controls.Add(btnReset);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Name = "FrmStopwatch";
            Text = "Stopwatch";
            Click += new System.EventHandler(FrmStopwatch_Click);
            Resize += new System.EventHandler(FrmStopwatch_Resize);
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblTimeElapsed;
        private System.Windows.Forms.Timer tmrStopwatch;
        private System.Windows.Forms.Button btnTarget;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Button btnDecoy;
    }
}
