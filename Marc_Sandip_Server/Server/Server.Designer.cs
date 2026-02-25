namespace Server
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
            UI_NumberLbl = new Label();
            txtMessages = new ListBox();
            chkDisconnectOnWin = new CheckBox();
            SuspendLayout();
            // 
            // UI_NumberLbl
            // 
            UI_NumberLbl.AutoSize = true;
            UI_NumberLbl.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            UI_NumberLbl.Location = new Point(88, 76);
            UI_NumberLbl.Name = "UI_NumberLbl";
            UI_NumberLbl.Size = new Size(111, 86);
            UI_NumberLbl.TabIndex = 0;
            UI_NumberLbl.Text = "00";
            // 
            // txtMessages
            // 
            txtMessages.FormattingEnabled = true;
            txtMessages.ItemHeight = 15;
            txtMessages.Location = new Point(296, 50);
            txtMessages.Margin = new Padding(3, 2, 3, 2);
            txtMessages.Name = "txtMessages";
            txtMessages.RightToLeft = RightToLeft.No;
            txtMessages.ScrollAlwaysVisible = true;
            txtMessages.Size = new Size(375, 139);
            txtMessages.TabIndex = 1;
            // 
            // chkDisconnectOnWin
            // 
            chkDisconnectOnWin.AutoSize = true;
            chkDisconnectOnWin.Location = new Point(128, 252);
            chkDisconnectOnWin.Margin = new Padding(3, 2, 3, 2);
            chkDisconnectOnWin.Name = "chkDisconnectOnWin";
            chkDisconnectOnWin.Size = new Size(128, 19);
            chkDisconnectOnWin.TabIndex = 2;
            chkDisconnectOnWin.Text = "Disconnect On Win";
            chkDisconnectOnWin.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 338);
            Controls.Add(chkDisconnectOnWin);
            Controls.Add(txtMessages);
            Controls.Add(UI_NumberLbl);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "NumGuess Server";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label UI_NumberLbl;
        private ListBox txtMessages;
        private CheckBox chkDisconnectOnWin;
    }
}
