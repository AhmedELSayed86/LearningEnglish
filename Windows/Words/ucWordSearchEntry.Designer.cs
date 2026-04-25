namespace LearningEnglish.Windows.Words
{
    partial class ucWordSearchEntry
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
            if(disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtWord = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvSearchResalt = new System.Windows.Forms.DataGridView();
            this.Word = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MeaningText = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ExampleSentence = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ExampleSentenceTranslation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LanguageName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GradeLevelMask = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IsCoreWord = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.WordType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cbLanguage = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSearchResalt)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtWord
            // 
            this.txtWord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.txtWord.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(102)))), ((int)(((byte)(0)))));
            this.txtWord.Location = new System.Drawing.Point(668, 43);
            this.txtWord.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.txtWord.Name = "txtWord";
            this.txtWord.Size = new System.Drawing.Size(300, 30);
            this.txtWord.TabIndex = 3;
            this.txtWord.TextChanged += new System.EventHandler(this.txtWord_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(978, 47);
            this.label2.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 23);
            this.label2.TabIndex = 4;
            this.label2.Text = "الكلمة";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dgvSearchResalt
            // 
            this.dgvSearchResalt.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSearchResalt.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Word,
            this.MeaningText,
            this.ExampleSentence,
            this.ExampleSentenceTranslation,
            this.LanguageName,
            this.GradeLevelMask,
            this.IsCoreWord,
            this.WordType});
            this.dgvSearchResalt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSearchResalt.Location = new System.Drawing.Point(3, 26);
            this.dgvSearchResalt.Name = "dgvSearchResalt";
            this.dgvSearchResalt.RowHeadersWidth = 51;
            this.dgvSearchResalt.RowTemplate.Height = 26;
            this.dgvSearchResalt.Size = new System.Drawing.Size(1305, 544);
            this.dgvSearchResalt.TabIndex = 5;
            // 
            // Word
            // 
            this.Word.HeaderText = "الكلمة";
            this.Word.MinimumWidth = 6;
            this.Word.Name = "Word";
            this.Word.ReadOnly = true;
            this.Word.Width = 125;
            // 
            // MeaningText
            // 
            this.MeaningText.HeaderText = "المعنى";
            this.MeaningText.MinimumWidth = 6;
            this.MeaningText.Name = "MeaningText";
            this.MeaningText.ReadOnly = true;
            this.MeaningText.Width = 125;
            // 
            // ExampleSentence
            // 
            this.ExampleSentence.HeaderText = "الجملة";
            this.ExampleSentence.MinimumWidth = 6;
            this.ExampleSentence.Name = "ExampleSentence";
            this.ExampleSentence.ReadOnly = true;
            this.ExampleSentence.Width = 125;
            // 
            // ExampleSentenceTranslation
            // 
            this.ExampleSentenceTranslation.HeaderText = "ترجمة الجملة";
            this.ExampleSentenceTranslation.MinimumWidth = 6;
            this.ExampleSentenceTranslation.Name = "ExampleSentenceTranslation";
            this.ExampleSentenceTranslation.ReadOnly = true;
            this.ExampleSentenceTranslation.Width = 125;
            // 
            // LanguageName
            // 
            this.LanguageName.HeaderText = "اللغة";
            this.LanguageName.MinimumWidth = 6;
            this.LanguageName.Name = "LanguageName";
            this.LanguageName.ReadOnly = true;
            this.LanguageName.Width = 125;
            // 
            // GradeLevelMask
            // 
            this.GradeLevelMask.HeaderText = "الصف الدراسي";
            this.GradeLevelMask.MinimumWidth = 6;
            this.GradeLevelMask.Name = "GradeLevelMask";
            this.GradeLevelMask.ReadOnly = true;
            this.GradeLevelMask.Width = 125;
            // 
            // IsCoreWord
            // 
            this.IsCoreWord.HeaderText = "كلمة اساسية";
            this.IsCoreWord.MinimumWidth = 6;
            this.IsCoreWord.Name = "IsCoreWord";
            this.IsCoreWord.ReadOnly = true;
            this.IsCoreWord.Width = 125;
            // 
            // WordType
            // 
            this.WordType.HeaderText = "نوع الكلمة";
            this.WordType.MinimumWidth = 6;
            this.WordType.Name = "WordType";
            this.WordType.ReadOnly = true;
            this.WordType.Width = 125;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgvSearchResalt);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.groupBox1.Location = new System.Drawing.Point(0, 116);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox1.Size = new System.Drawing.Size(1311, 573);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "نتائج البحث";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cbLanguage);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.txtWord);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.groupBox2.Location = new System.Drawing.Point(0, 0);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox2.Size = new System.Drawing.Size(1311, 116);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "الفلتر";
            // 
            // cbLanguage
            // 
            this.cbLanguage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.cbLanguage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(102)))), ((int)(((byte)(0)))));
            this.cbLanguage.FormattingEnabled = true;
            this.cbLanguage.Items.AddRange(new object[] {
            " VeryEasy = 1,",
            " Easy = 2,",
            " Normal = 3,",
            " Hard = 4,",
            " VeryHard = 5,       ",
            " Mastery = 6  "});
            this.cbLanguage.Location = new System.Drawing.Point(286, 43);
            this.cbLanguage.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.cbLanguage.Name = "cbLanguage";
            this.cbLanguage.Size = new System.Drawing.Size(229, 31);
            this.cbLanguage.TabIndex = 6;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(525, 47);
            this.label6.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(39, 23);
            this.label6.TabIndex = 5;
            this.label6.Text = "اللغة";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ucWordSearchEntry
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.Name = "ucWordSearchEntry";
            this.Size = new System.Drawing.Size(1311, 689);
            this.Load += new System.EventHandler(this.ucWordSearchEntry_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSearchResalt)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox txtWord;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvSearchResalt;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox cbLanguage;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Word;
        private System.Windows.Forms.DataGridViewTextBoxColumn MeaningText;
        private System.Windows.Forms.DataGridViewTextBoxColumn ExampleSentence;
        private System.Windows.Forms.DataGridViewTextBoxColumn ExampleSentenceTranslation;
        private System.Windows.Forms.DataGridViewTextBoxColumn LanguageName;
        private System.Windows.Forms.DataGridViewTextBoxColumn GradeLevelMask;
        private System.Windows.Forms.DataGridViewTextBoxColumn IsCoreWord;
        private System.Windows.Forms.DataGridViewTextBoxColumn WordType;
    }
}
