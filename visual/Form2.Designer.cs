namespace word_search
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelGameName = new Label();
            buttonStartGame = new Button();
            buttonResults = new Button();
            buttonSettings = new Button();
            SuspendLayout();
            // 
            // labelGameName
            // 
            labelGameName.AutoSize = true;
            labelGameName.BackColor = SystemColors.Control;
            labelGameName.Font = new Font("Franklin Gothic Medium", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelGameName.Location = new Point(70, 55);
            labelGameName.Name = "labelGameName";
            labelGameName.Size = new Size(233, 43);
            labelGameName.TabIndex = 0;
            labelGameName.Text = "Word Search";
            // 
            // buttonStartGame
            // 
            buttonStartGame.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonStartGame.Location = new Point(92, 132);
            buttonStartGame.Name = "buttonStartGame";
            buttonStartGame.Size = new Size(186, 31);
            buttonStartGame.TabIndex = 1;
            buttonStartGame.Text = "Начать игру";
            buttonStartGame.UseVisualStyleBackColor = true;
            buttonStartGame.Click += buttonStartGame_Click;
            // 
            // buttonResults
            // 
            buttonResults.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonResults.Location = new Point(92, 187);
            buttonResults.Name = "buttonResults";
            buttonResults.Size = new Size(186, 31);
            buttonResults.TabIndex = 2;
            buttonResults.Text = "Результаты";
            buttonResults.UseVisualStyleBackColor = true;
            buttonResults.Click += buttonResults_Click;
            // 
            // buttonSettings
            // 
            buttonSettings.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonSettings.Location = new Point(92, 242);
            buttonSettings.Name = "buttonSettings";
            buttonSettings.Size = new Size(186, 31);
            buttonSettings.TabIndex = 3;
            buttonSettings.Text = "Настройки";
            buttonSettings.UseVisualStyleBackColor = true;
            buttonSettings.Click += button3_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(368, 356);
            Controls.Add(buttonSettings);
            Controls.Add(buttonResults);
            Controls.Add(buttonStartGame);
            Controls.Add(labelGameName);
            Name = "Form2";
            Text = "Меню";
            Load += Form2_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelGameName;
        private Button buttonStartGame;
        private Button buttonResults;
        private Button buttonSettings;
    }
}