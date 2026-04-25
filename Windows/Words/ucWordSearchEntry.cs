using Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LearningEnglish.Windows.Words
{
    public partial class ucWordSearchEntry : UserControl
    {
        public ucWordSearchEntry()
        {
            InitializeComponent();
        }

        private void ucWordSearchEntry_Load(object sender, EventArgs e)
        {

        }

        private void txtWord_TextChanged(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtWord.Text))
            {
                dgvSearchResalt.DataSource = null;
                return;
            }
            Search();
        }

        private async void Search()
        {
            dgvSearchResalt.DataSource = await clsMeaning.GetMeaningsByWordTextAsync(txtWord.Text);
        }
    }
}
