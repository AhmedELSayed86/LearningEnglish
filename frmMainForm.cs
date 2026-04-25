using LearningEnglish.Windows;
using LearningEnglish.Windows.Memorizing;
using LearningEnglish.Windows.Users;
using LearningEnglish.Windows.Words;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace LearningEnglish
{
    public partial class frmMainForm : Form
    {
        public frmMainForm()
        {
            InitializeComponent();
        }

        private void OpenChildForm(Form childForm)
        {
            // إغلاق أي نموذج فرعي مفتوح حاليًا
            foreach(Form form in this.MdiChildren)
            {
                form.Close();
            }
            // فتح النموذج الفرعي الجديد
            childForm.MdiParent = this;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.WindowState = FormWindowState.Normal;
            childForm.Dock = DockStyle.Fill;
            childForm.Show();

        }

        private void OpenHome()
        {
            frmHome frm = new frmHome();
            frm.MdiParent = this;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.WindowState = FormWindowState.Normal;
            frm.Dock = DockStyle.Fill;
        }

        private void listUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListUser frm = new frmListUser();
            frm.OpenHome += OpenHome;
            OpenChildForm(frm);
        }

        private void frmMainForm_Load(object sender, EventArgs e)
        {
            OpenHome();
            this.BackColor = Color.White;
            this.Refresh();
        }

        private void addWordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddMeaning frm = new frmAddMeaning();
            frm.DataBack += OpenHome;
            OpenChildForm(frm);
        }

        private void editeWordToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void listWordsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListWord frm = new frmListWord();
            frm.OpenHome += OpenHome;
            OpenChildForm(frm);
        }

        private void addMeiningToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {

        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            OpenHome();
        }

        private void writingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frmWritingMemorization frm = new frmWritingMemorization();
            //frm.OpenHome += OpenHome;
            //OpenChildForm(frm);
        }

        private void frmMainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
