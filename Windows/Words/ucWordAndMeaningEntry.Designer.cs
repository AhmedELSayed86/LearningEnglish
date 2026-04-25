namespace LearningEnglish.Windows.Words
{
    partial class ucWordAndMeaningEntry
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
            this.ucWordEntry1 = new LearningEnglish.Windows.Words.ucWordEntry();
            this.ucMeaningEntry1 = new LearningEnglish.Windows.Words.ucMeaningEntry();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ucWordEntry1
            // 
            this.ucWordEntry1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.ucWordEntry1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucWordEntry1.Location = new System.Drawing.Point(91, 15);
            this.ucWordEntry1.Name = "ucWordEntry1";
            this.ucWordEntry1.Size = new System.Drawing.Size(717, 175);
            this.ucWordEntry1.TabIndex = 0;
            // 
            // ucMeaningEntry1
            // 
            this.ucMeaningEntry1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.ucMeaningEntry1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucMeaningEntry1.ForeColor = System.Drawing.SystemColors.Control;
            this.ucMeaningEntry1.Location = new System.Drawing.Point(5, 180);
            this.ucMeaningEntry1.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.ucMeaningEntry1.Name = "ucMeaningEntry1";
            this.ucMeaningEntry1.Size = new System.Drawing.Size(889, 396);
            this.ucMeaningEntry1.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.ucWordEntry1);
            this.groupBox1.Controls.Add(this.ucMeaningEntry1);
            this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.groupBox1.Location = new System.Drawing.Point(6, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox1.Size = new System.Drawing.Size(899, 586);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "الكلمة ومعناها";
            // 
            // ucWordAndMeaningEntry
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.Name = "ucWordAndMeaningEntry";
            this.Size = new System.Drawing.Size(911, 595);
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private ucWordEntry ucWordEntry1;
        private ucMeaningEntry ucMeaningEntry1;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}
