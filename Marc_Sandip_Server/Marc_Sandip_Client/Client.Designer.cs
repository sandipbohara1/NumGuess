namespace Marc_Sandip_Client
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Connect_With_Marc_Btn = new Button();
            UI_Connect_Sandip_Btn = new Button();
            UI_Con_Status_Tbx = new TextBox();
            trackBar1 = new TrackBar();
            UI_GuessBtn = new Button();
            UI_minLbl = new Label();
            UI_CurrentLbl = new Label();
            UI_maxlbl = new Label();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            SuspendLayout();
            // 
            // Connect_With_Marc_Btn
            // 
            Connect_With_Marc_Btn.Location = new Point(28, 24);
            Connect_With_Marc_Btn.Name = "Connect_With_Marc_Btn";
            Connect_With_Marc_Btn.Size = new Size(142, 23);
            Connect_With_Marc_Btn.TabIndex = 0;
            Connect_With_Marc_Btn.Text = "Connect With Marc";
            Connect_With_Marc_Btn.UseVisualStyleBackColor = true;
            Connect_With_Marc_Btn.Click += Connect_With_Marc_Btn_Click;
            // 
            // UI_Connect_Sandip_Btn
            // 
            UI_Connect_Sandip_Btn.Location = new Point(207, 24);
            UI_Connect_Sandip_Btn.Name = "UI_Connect_Sandip_Btn";
            UI_Connect_Sandip_Btn.Size = new Size(142, 23);
            UI_Connect_Sandip_Btn.TabIndex = 1;
            UI_Connect_Sandip_Btn.Text = "Connect With Sandip";
            UI_Connect_Sandip_Btn.UseVisualStyleBackColor = true;
            UI_Connect_Sandip_Btn.Click += UI_Connect_Sandip_Btn_Click;
            // 
            // UI_Con_Status_Tbx
            // 
            UI_Con_Status_Tbx.Location = new Point(28, 65);
            UI_Con_Status_Tbx.Name = "UI_Con_Status_Tbx";
            UI_Con_Status_Tbx.Size = new Size(703, 23);
            UI_Con_Status_Tbx.TabIndex = 2;
            // 
            // trackBar1
            // 
            trackBar1.Location = new Point(62, 193);
            trackBar1.Maximum = 1000;
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(686, 45);
            trackBar1.TabIndex = 3;
            trackBar1.Scroll += trackBar1_Scroll;
            // 
            // UI_GuessBtn
            // 
            UI_GuessBtn.Location = new Point(363, 306);
            UI_GuessBtn.Name = "UI_GuessBtn";
            UI_GuessBtn.Size = new Size(75, 23);
            UI_GuessBtn.TabIndex = 4;
            UI_GuessBtn.Text = "Guess!";
            UI_GuessBtn.UseVisualStyleBackColor = true;
            UI_GuessBtn.Click += UI_GuessBtn_Click;
            // 
            // UI_minLbl
            // 
            UI_minLbl.AutoSize = true;
            UI_minLbl.Location = new Point(72, 220);
            UI_minLbl.Name = "UI_minLbl";
            UI_minLbl.Size = new Size(40, 15);
            UI_minLbl.TabIndex = 5;
            UI_minLbl.Text = "min: 0";
            // 
            // UI_CurrentLbl
            // 
            UI_CurrentLbl.AutoSize = true;
            UI_CurrentLbl.Location = new Point(363, 223);
            UI_CurrentLbl.Name = "UI_CurrentLbl";
            UI_CurrentLbl.Size = new Size(50, 15);
            UI_CurrentLbl.TabIndex = 5;
            UI_CurrentLbl.Text = "Current:";
            UI_CurrentLbl.Click += label2_Click;
            // 
            // UI_maxlbl
            // 
            UI_maxlbl.AutoSize = true;
            UI_maxlbl.Location = new Point(664, 220);
            UI_maxlbl.Name = "UI_maxlbl";
            UI_maxlbl.Size = new Size(60, 15);
            UI_maxlbl.TabIndex = 5;
            UI_maxlbl.Text = "max: 1000";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 377);
            Controls.Add(UI_maxlbl);
            Controls.Add(UI_CurrentLbl);
            Controls.Add(UI_minLbl);
            Controls.Add(UI_GuessBtn);
            Controls.Add(trackBar1);
            Controls.Add(UI_Con_Status_Tbx);
            Controls.Add(UI_Connect_Sandip_Btn);
            Controls.Add(Connect_With_Marc_Btn);
            Name = "Form1";
            Text = "NumGuess Client";
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Connect_With_Marc_Btn;
        private Button UI_Connect_Sandip_Btn;
        private TextBox UI_Con_Status_Tbx;
        private TrackBar trackBar1;
        private Button UI_GuessBtn;
        private Label UI_minLbl;
        private Label UI_CurrentLbl;
        private Label UI_maxlbl;
    }
}
