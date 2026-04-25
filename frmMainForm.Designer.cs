namespace LearningEnglish
{
    partial class frmMainForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMainForm));
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.userToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addUserToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editUserToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listUserToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.wordsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addWordToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editeWordToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listWordsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.المعانيToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addMeiningToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.memorizationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.writingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Location = new System.Drawing.Point(0, 596);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1213, 22);
            this.statusStrip1.TabIndex = 6;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // userToolStripMenuItem
            // 
            this.userToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addUserToolStripMenuItem,
            this.editUserToolStripMenuItem,
            this.listUserToolStripMenuItem});
            this.userToolStripMenuItem.Name = "userToolStripMenuItem";
            this.userToolStripMenuItem.Size = new System.Drawing.Size(114, 29);
            this.userToolStripMenuItem.Text = "المستخدمين";
            // 
            // addUserToolStripMenuItem
            // 
            this.addUserToolStripMenuItem.Name = "addUserToolStripMenuItem";
            this.addUserToolStripMenuItem.Size = new System.Drawing.Size(187, 30);
            this.addUserToolStripMenuItem.Text = "AddUser";
            // 
            // editUserToolStripMenuItem
            // 
            this.editUserToolStripMenuItem.Name = "editUserToolStripMenuItem";
            this.editUserToolStripMenuItem.Size = new System.Drawing.Size(187, 30);
            this.editUserToolStripMenuItem.Text = "EditUser";
            // 
            // listUserToolStripMenuItem
            // 
            this.listUserToolStripMenuItem.Name = "listUserToolStripMenuItem";
            this.listUserToolStripMenuItem.Size = new System.Drawing.Size(187, 30);
            this.listUserToolStripMenuItem.Text = "ListUser";
            this.listUserToolStripMenuItem.Click += new System.EventHandler(this.listUserToolStripMenuItem_Click);
            // 
            // wordsToolStripMenuItem
            // 
            this.wordsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addWordToolStripMenuItem,
            this.editeWordToolStripMenuItem,
            this.listWordsToolStripMenuItem});
            this.wordsToolStripMenuItem.Name = "wordsToolStripMenuItem";
            this.wordsToolStripMenuItem.Size = new System.Drawing.Size(79, 29);
            this.wordsToolStripMenuItem.Text = "الكلمات";
            // 
            // addWordToolStripMenuItem
            // 
            this.addWordToolStripMenuItem.Name = "addWordToolStripMenuItem";
            this.addWordToolStripMenuItem.Size = new System.Drawing.Size(206, 30);
            this.addWordToolStripMenuItem.Text = "AddWord";
            this.addWordToolStripMenuItem.Click += new System.EventHandler(this.addWordToolStripMenuItem_Click);
            // 
            // editeWordToolStripMenuItem
            // 
            this.editeWordToolStripMenuItem.Name = "editeWordToolStripMenuItem";
            this.editeWordToolStripMenuItem.Size = new System.Drawing.Size(206, 30);
            this.editeWordToolStripMenuItem.Text = "EditeWord";
            this.editeWordToolStripMenuItem.Click += new System.EventHandler(this.editeWordToolStripMenuItem_Click);
            // 
            // listWordsToolStripMenuItem
            // 
            this.listWordsToolStripMenuItem.Name = "listWordsToolStripMenuItem";
            this.listWordsToolStripMenuItem.Size = new System.Drawing.Size(206, 30);
            this.listWordsToolStripMenuItem.Text = "ListWords";
            this.listWordsToolStripMenuItem.Click += new System.EventHandler(this.listWordsToolStripMenuItem_Click);
            // 
            // المعانيToolStripMenuItem
            // 
            this.المعانيToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addMeiningToolStripMenuItem});
            this.المعانيToolStripMenuItem.Name = "المعانيToolStripMenuItem";
            this.المعانيToolStripMenuItem.Size = new System.Drawing.Size(78, 29);
            this.المعانيToolStripMenuItem.Text = "المعاني";
            // 
            // addMeiningToolStripMenuItem
            // 
            this.addMeiningToolStripMenuItem.Name = "addMeiningToolStripMenuItem";
            this.addMeiningToolStripMenuItem.Size = new System.Drawing.Size(222, 30);
            this.addMeiningToolStripMenuItem.Text = "AddMeining";
            this.addMeiningToolStripMenuItem.Click += new System.EventHandler(this.addMeiningToolStripMenuItem_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.userToolStripMenuItem,
            this.wordsToolStripMenuItem,
            this.المعانيToolStripMenuItem,
            this.memorizationToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1213, 33);
            this.menuStrip1.TabIndex = 2;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // memorizationToolStripMenuItem
            // 
            this.memorizationToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.writingToolStripMenuItem});
            this.memorizationToolStripMenuItem.Name = "memorizationToolStripMenuItem";
            this.memorizationToolStripMenuItem.Size = new System.Drawing.Size(165, 29);
            this.memorizationToolStripMenuItem.Text = "Memorization";
            // 
            // writingToolStripMenuItem
            // 
            this.writingToolStripMenuItem.Name = "writingToolStripMenuItem";
            this.writingToolStripMenuItem.Size = new System.Drawing.Size(173, 30);
            this.writingToolStripMenuItem.Text = "Writing";
            this.writingToolStripMenuItem.Click += new System.EventHandler(this.writingToolStripMenuItem_Click);
            // 
            // timer1
            // 
            this.timer1.Interval = 1;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // frmMainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.ClientSize = new System.Drawing.Size(1213, 618);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Times New Roman", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.Name = "frmMainForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmMainForm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMainForm_FormClosing);
            this.Load += new System.EventHandler(this.frmMainForm_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripMenuItem userToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addUserToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editUserToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listUserToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem wordsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addWordToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editeWordToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listWordsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem المعانيToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addMeiningToolStripMenuItem;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ToolStripMenuItem memorizationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem writingToolStripMenuItem;
    }
}