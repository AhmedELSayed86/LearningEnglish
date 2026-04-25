using Business;
using System.Windows.Forms;

namespace LearningEnglish.Windows.Words
{
    public partial class frmAddMeaning : Form
    {
        public delegate void DataBackEventHandler();

        public event DataBackEventHandler DataBack;

        enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode;
        private int _UserID;
        private clsUser _User;
        public frmAddMeaning()
        {
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, System.EventArgs e)
        { this.Close();
            DataBack.Invoke();
           
        }
    }
}
