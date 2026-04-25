namespace LearningEnglish.Windows
{
    partial class frmHome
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
            this.btnChickMemorized = new System.Windows.Forms.Button();
            this.btnMemorized = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnChickMemorized
            // 
            this.btnChickMemorized.BackColor = System.Drawing.Color.Transparent;
            this.btnChickMemorized.FlatAppearance.BorderSize = 2;
            this.btnChickMemorized.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChickMemorized.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChickMemorized.ForeColor = System.Drawing.Color.DodgerBlue;
            this.btnChickMemorized.Image = global::LearningEnglish.Properties.Resources.brainstorm_skill64px;
            this.btnChickMemorized.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnChickMemorized.Location = new System.Drawing.Point(911, 123);
            this.btnChickMemorized.Name = "btnChickMemorized";
            this.btnChickMemorized.Size = new System.Drawing.Size(137, 112);
            this.btnChickMemorized.TabIndex = 9;
            this.btnChickMemorized.Text = "اختبار الحفظ";
            this.btnChickMemorized.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnChickMemorized.UseVisualStyleBackColor = false;
            this.btnChickMemorized.Click += new System.EventHandler(this.btnChickMemorized_Click);
            // 
            // btnMemorized
            // 
            this.btnMemorized.AutoSize = true;
            this.btnMemorized.BackColor = System.Drawing.Color.Transparent;
            this.btnMemorized.FlatAppearance.BorderSize = 2;
            this.btnMemorized.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMemorized.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMemorized.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnMemorized.Image = global::LearningEnglish.Properties.Resources.brainstorm_skill_64px;
            this.btnMemorized.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnMemorized.Location = new System.Drawing.Point(958, 12);
            this.btnMemorized.Name = "btnMemorized";
            this.btnMemorized.Size = new System.Drawing.Size(90, 105);
            this.btnMemorized.TabIndex = 9;
            this.btnMemorized.Text = "الحفظ";
            this.btnMemorized.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnMemorized.UseVisualStyleBackColor = false;
            this.btnMemorized.Click += new System.EventHandler(this.btnMemorized_Click);
            // 
            // frmHome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::LearningEnglish.Properties.Resources.languagecurricula;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1060, 533);
            this.Controls.Add(this.btnChickMemorized);
            this.Controls.Add(this.btnMemorized);
            this.DoubleBuffered = true;
            this.Name = "frmHome";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnMemorized;
        private System.Windows.Forms.Button btnChickMemorized;
    }
}
