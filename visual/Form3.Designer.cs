namespace word_search
{
    partial class Form3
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
            labelResults = new Label();
            buttonback = new Button();
            dataGridViewScore = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridViewScore).BeginInit();
            SuspendLayout();
            // 
            // labelResults
            // 
            labelResults.AutoSize = true;
            labelResults.BackColor = SystemColors.Control;
            labelResults.Font = new Font("Franklin Gothic Medium", 17F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelResults.Location = new Point(194, 47);
            labelResults.Name = "labelResults";
            labelResults.Size = new Size(171, 37);
            labelResults.TabIndex = 1;
            labelResults.Text = "Результаты";
            // 
            // buttonback
            // 
            buttonback.Location = new Point(231, 317);
            buttonback.Name = "buttonback";
            buttonback.Size = new Size(94, 29);
            buttonback.TabIndex = 2;
            buttonback.Text = "Назад";
            buttonback.UseVisualStyleBackColor = true;
            buttonback.Click += buttonback_Click;
            // 
            // dataGridViewScore
            // 
            dataGridViewScore.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewScore.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3 });
            dataGridViewScore.Location = new Point(63, 112);
            dataGridViewScore.Name = "dataGridViewScore";
            dataGridViewScore.RowHeadersWidth = 51;
            dataGridViewScore.Size = new Size(428, 188);
            dataGridViewScore.TabIndex = 3;
            // 
            // Column1
            // 
            Column1.HeaderText = "Column1";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // Column2
            // 
            Column2.HeaderText = "Column2";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // Column3
            // 
            Column3.HeaderText = "Column3";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.Width = 125;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(565, 377);
            Controls.Add(dataGridViewScore);
            Controls.Add(buttonback);
            Controls.Add(labelResults);
            Name = "Form3";
            Text = "Результаты";
            ((System.ComponentModel.ISupportInitialize)dataGridViewScore).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelResults;
        private Button buttonback;
        private DataGridView dataGridViewScore;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
    }
}