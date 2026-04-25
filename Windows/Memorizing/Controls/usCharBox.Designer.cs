namespace LearningEnglish.Windows.Memorizing.Controls
{
    partial class usCharBox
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
            this.txtChar = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // txtChar
            // 
            this.txtChar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.txtChar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtChar.Font = new System.Drawing.Font("Andika", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtChar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(66)))), ((int)(((byte)(0)))));
            this.txtChar.Location = new System.Drawing.Point(2, 2);
            this.txtChar.MaxLength = 1;
            this.txtChar.Name = "txtChar";
            this.txtChar.Size = new System.Drawing.Size(41, 65);
            this.txtChar.TabIndex = 0;
            this.txtChar.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtChar.WordWrap = false;
            this.txtChar.TextChanged += new System.EventHandler(this.txtChar_TextChanged);
            this.txtChar.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtChar_KeyDown);
            this.txtChar.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtChar_KeyPress);
            // 
            // usCharBox
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.Yellow;
            this.Controls.Add(this.txtChar);
            this.Font = new System.Drawing.Font("Andika", 24F);
            this.Name = "usCharBox";
            this.Size = new System.Drawing.Size(44, 68);
            this.Load += new System.EventHandler(this.usCharBox_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtChar;
    }
}
