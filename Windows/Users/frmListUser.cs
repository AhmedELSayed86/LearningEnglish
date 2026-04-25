using Business;
using System;
using System.Data;
using System.Windows.Forms;

namespace LearningEnglish.Windows.Users
{
    public partial class frmListUser : Form
    {
        public delegate void DataBackEventHandler();

        public event DataBackEventHandler OpenHome;
        public frmListUser()
        {
            InitializeComponent();
        }

        private async void LoadInfo()
        {
            var users = await clsUser.GetAllWithMeaningsAsync();
            DataTable dt = new DataTable();

            dt.Columns.Add("UserID", typeof(int));
            dt.Columns.Add("UserName", typeof(string));
            dt.Columns.Add("GradeLevelMask", typeof(int));
            dt.Columns.Add("CreationDate", typeof(DateTime));
            dt.Columns.Add("Notes", typeof(string));

            foreach(var user in users)
            {
                dt.Rows.Add(user.UserID, user.UserName, user.GradeLevelID, user.CreationDate, user.Notes);
            }

            dgvUsersInfoList.DataSource = dt;

            foreach(DataColumn col in dt.Columns)
            {
                coboxFilter.Items.Add(col.ColumnName);
            }
        }

        private void frmListUser_Load(object sender, EventArgs e)
        {
            LoadInfo();
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {

        }

        private void frmListUser_FormClosing(object sender, FormClosingEventArgs e)
        {
            OpenHome.Invoke();
        }
    }
}
