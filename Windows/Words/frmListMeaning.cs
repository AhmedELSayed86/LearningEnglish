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
    public partial class frmListMeaning : Form
    {
        public delegate void DataBackEventHandler();

        public event DataBackEventHandler OpenHome;
        public frmListMeaning()
        {
            InitializeComponent();
        }

        private void LoadInfo()
        {
            DataTable dt = clsMeaning.GetAllAsDataTableAsync().Result;

            dgvMeaningsInfoList.DataSource = dt;

            foreach(DataColumn col in dt.Columns)
            {
                coboxFilter.Items.Add(col.ColumnName);
            }
        }

        private void frmListMeaning_Load(object sender, EventArgs e)
        {
            LoadInfo();
        }

        private void OpenUserAddWindow(int UserID)
        {
            frmAddMeaning UserAdd = new frmAddMeaning();
            UserAdd.DataBack += LoadInfo;
            UserAdd.ShowDialog();
        }
          
        private void btnAddMeaning_Click(object sender, EventArgs e)
        {
 OpenUserAddWindow(-1);
        }

        private void frmListMeaning_FormClosing(object sender, FormClosingEventArgs e)
        {
            OpenHome.Invoke();
        }
    }
}
