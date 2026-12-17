namespace word_search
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
            Label label7;
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            Column8 = new DataGridViewTextBoxColumn();
            labeltime = new Label();
            labelScore = new Label();
            labelWordsFound = new Label();
            labelFindWorsd = new Label();
            labelWord1 = new Label();
            labelWord2 = new Label();
            labelWord3 = new Label();
            labelWord4 = new Label();
            button1 = new Button();
            button2 = new Button();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = SystemColors.ActiveCaption;
            label7.Font = new Font("Franklin Gothic Medium", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.Location = new Point(693, 364);
            label7.Name = "label7";
            label7.Size = new Size(0, 29);
            label7.TabIndex = 8;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeight = 45;
            dataGridView1.ColumnHeadersVisible = false;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6, Column7, Column8 });
            dataGridView1.Location = new Point(121, 111);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 100;
            dataGridView1.RowTemplate.Height = 50;
            dataGridView1.RowTemplate.ReadOnly = true;
            dataGridView1.ScrollBars = ScrollBars.None;
            dataGridView1.Size = new Size(439, 401);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Column1
            // 
            Column1.HeaderText = "Column1";
            Column1.MinimumWidth = 45;
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.HeaderText = "Column2";
            Column2.MinimumWidth = 45;
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.HeaderText = "Column3";
            Column3.MinimumWidth = 45;
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.HeaderText = "Column4";
            Column4.MinimumWidth = 45;
            Column4.Name = "Column4";
            // 
            // Column5
            // 
            Column5.HeaderText = "Column5";
            Column5.MinimumWidth = 45;
            Column5.Name = "Column5";
            // 
            // Column6
            // 
            Column6.HeaderText = "Column6";
            Column6.MinimumWidth = 45;
            Column6.Name = "Column6";
            // 
            // Column7
            // 
            Column7.HeaderText = "Column7";
            Column7.MinimumWidth = 45;
            Column7.Name = "Column7";
            // 
            // Column8
            // 
            Column8.HeaderText = "Column8";
            Column8.MinimumWidth = 45;
            Column8.Name = "Column8";
            // 
            // labeltime
            // 
            labeltime.AutoSize = true;
            labeltime.Font = new Font("Franklin Gothic Medium", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labeltime.Location = new Point(38, 40);
            labeltime.Name = "labeltime";
            labeltime.Size = new Size(156, 29);
            labeltime.TabIndex = 1;
            labeltime.Text = "Время : 00:00";
            // 
            // labelScore
            // 
            labelScore.AutoSize = true;
            labelScore.Font = new Font("Franklin Gothic Medium", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelScore.Location = new Point(369, 40);
            labelScore.Name = "labelScore";
            labelScore.Size = new Size(96, 29);
            labelScore.TabIndex = 2;
            labelScore.Text = "Очки : 0";
            labelScore.Click += label1_Click;
            // 
            // labelWordsFound
            // 
            labelWordsFound.AutoSize = true;
            labelWordsFound.Font = new Font("Franklin Gothic Medium", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelWordsFound.Location = new Point(693, 40);
            labelWordsFound.Name = "labelWordsFound";
            labelWordsFound.Size = new Size(207, 29);
            labelWordsFound.TabIndex = 3;
            labelWordsFound.Text = "Найдено слов : 0/4";
            // 
            // labelFindWorsd
            // 
            labelFindWorsd.AutoSize = true;
            labelFindWorsd.Font = new Font("Franklin Gothic Medium", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelFindWorsd.Location = new Point(648, 140);
            labelFindWorsd.Name = "labelFindWorsd";
            labelFindWorsd.Size = new Size(172, 34);
            labelFindWorsd.TabIndex = 4;
            labelFindWorsd.Text = "Найди слова:";
            // 
            // labelWord1
            // 
            labelWord1.AutoSize = true;
            labelWord1.BackColor = SystemColors.ActiveCaption;
            labelWord1.Font = new Font("Franklin Gothic Medium", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            labelWord1.Location = new Point(693, 197);
            labelWord1.Name = "labelWord1";
            labelWord1.Size = new Size(66, 29);
            labelWord1.TabIndex = 5;
            labelWord1.Text = "Тени";
            // 
            // labelWord2
            // 
            labelWord2.AutoSize = true;
            labelWord2.BackColor = SystemColors.ActiveCaption;
            labelWord2.Font = new Font("Franklin Gothic Medium", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            labelWord2.Location = new Point(693, 253);
            labelWord2.Name = "labelWord2";
            labelWord2.Size = new Size(83, 29);
            labelWord2.TabIndex = 6;
            labelWord2.Text = "Танцы";
            // 
            // labelWord3
            // 
            labelWord3.AutoSize = true;
            labelWord3.BackColor = SystemColors.ActiveCaption;
            labelWord3.Font = new Font("Franklin Gothic Medium", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            labelWord3.Location = new Point(693, 309);
            labelWord3.Name = "labelWord3";
            labelWord3.Size = new Size(82, 29);
            labelWord3.TabIndex = 7;
            labelWord3.Text = "Кайен";
            // 
            // labelWord4
            // 
            labelWord4.AutoSize = true;
            labelWord4.BackColor = SystemColors.ActiveCaption;
            labelWord4.Font = new Font("Franklin Gothic Medium", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            labelWord4.Location = new Point(693, 364);
            labelWord4.Name = "labelWord4";
            labelWord4.Size = new Size(71, 29);
            labelWord4.TabIndex = 9;
            labelWord4.Text = "Фанк";
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveBorder;
            button1.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button1.Location = new Point(242, 580);
            button1.Name = "button1";
            button1.Size = new Size(178, 81);
            button1.TabIndex = 10;
            button1.Text = "Новая игра";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.ActiveBorder;
            button2.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button2.Location = new Point(485, 580);
            button2.Name = "button2";
            button2.Size = new Size(178, 81);
            button2.TabIndex = 11;
            button2.Text = "В меню";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(927, 694);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(labelWord4);
            Controls.Add(label7);
            Controls.Add(labelWord3);
            Controls.Add(labelWord2);
            Controls.Add(labelWord1);
            Controls.Add(labelFindWorsd);
            Controls.Add(labelWordsFound);
            Controls.Add(labelScore);
            Controls.Add(labeltime);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Word Search - Game";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn Column8;
        private Label labeltime;
        private Label labelScore;
        private Label labelWordsFound;
        private Label labelFindWorsd;
        private Label labelWord1;
        private Label labelWord2;
        private Label labelWord3;
        private Label labelWord4;
        private Button button1;
        private Button button2;
    }
}
