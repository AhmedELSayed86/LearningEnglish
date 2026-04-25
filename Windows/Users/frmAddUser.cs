using Business;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace LearningEnglish.Windows.Users
{
    public partial class frmAddUser : Form
    {
        public delegate void DataBackEventHandler();

        public event DataBackEventHandler DataBack;

        enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode;
        private int _UserID;
        private clsUser _User;

        public frmAddUser(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;

            if(_UserID == -1)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;
        }

        private void frmAddUser_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void _LoadData()
        {
            if(_Mode == enMode.AddNew)
            {
                lblMode.Text = "Add New User";
                _User = new clsUser();
                return;
            }

            _User = clsUser.FindAsync(_UserID).Result;

            if(_User == null)
            {
                MessageBox.Show( "This form will be closed becouse no User with ID = "+ _UserID.ToString()+ ".","Info");

                this.Close();
                return;
            }
            lblMode.Text = $"Edit User ID = {_User.UserID}";
            lblUserID.Text = _User.UserID.ToString();
            txtUserName.Text = _User.UserName.ToString();
            //maskedPassword.Text = _User.Password;
            //maskedConfirm.Text = _User.Password;
            //txtEmail.Text = _User.Email;
            //txtNote.Text = _User.Note;

            btnSave.Enabled = true;

            //if(_User.IsActive == true)
            //{
            //    chkBoxIsActive.Checked = true;
            //}
            //else
            //{
            //    chkBoxIsActive.Checked = false;
            //}
        }

        private void _Save()
        {
            try
            {
                if(string.IsNullOrWhiteSpace(txtUserName.Text))
                {
                    throw new InvalidOperationException("UserName No is required.");
                }
                else
                {
                    _User.UserName = txtUserName.Text;
                }

                if(string.IsNullOrWhiteSpace(maskedPassword.Text))
                {
                    throw new InvalidOperationException("Password No is required.");
                }


                if(maskedPassword.Text != maskedConfirm.Text)
                {
                    throw new InvalidOperationException("Password not equal Confirm.");
                }
                else
                {
                    //_User.Password = maskedPassword.Text;
                }

                //_User.IsActive = chkBoxIsActive.Checked;

                //if(_User.Save())
                //{
                //    MessageBox.Show( "Saved Successfully","Save");
                //}
                //else
                //{
                //    MessageBox.Show("Error in saving", "Error");
                //}
                _Mode = enMode.Update;
                lblMode.Text = $"Edit User ID = {_User.UserID}";
                lblUserID.Text = _User.UserID.ToString();
            }
            catch(Exception ex)
            {
                MessageBox.Show( "All fields must be completed.\n" + ex.Message,"Info");
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //if(ISUserFound() && _Mode == enMode.AddNew)
            //{
            //    MessageBox.Show( "This UserName is already exist","Error");
            //    return;
            //}
            _Save();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DataBack?.Invoke();
            Close();
        }

        //private bool ISUserFound()
        //{
        //    string UserName = txtUserName.Text;
        //    return clsUser.IsUserExist(UserName);
        //}

        //private bool IsPersonFound()
        //{
        //    int ID = int.Parse(lblUserID.Text);
        //    return clsUser.IsUserExist(ID);
        //}

        private void MaskedTextBoxCursorPositioned(object sender, EventArgs e)
        {
            // This method will prevent the cursor from being positioned in the middle
            //of a textbox when the user clicks in it.
            MaskedTextBox textBox = sender as MaskedTextBox;
            if(textBox != null)
            {
                this.BeginInvoke((MethodInvoker)delegate ()
                {
                    int pos = textBox.SelectionStart;
                    if(pos > textBox.Text.Length)
                        pos = textBox.Text.Length;
                    textBox.Select(pos, 0);
                });
            }
        }

        private void MaskedTextBox_Enter(object sender, EventArgs e)
        {
            MaskedTextBoxCursorPositioned(sender, e);
        }

        private void MaskedTextBox_Click(object sender, EventArgs e)
        {
            MaskedTextBoxCursorPositioned(sender, e);
        }

        private void ctrlFindPerson1_OnPersonSelected(int obj)
        {
            //lblPersonID.Text = obj.ToString();
            //MyMessageBox.Show("Info", "ID fr Person Selected= ", obj.ToString(), ".");
        }

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtUserName.Text))
            {
                e.Cancel = true;
                txtUserName.Focus();
                //errorProvider1.SetError(txtUserName, "UserName is required.");
            }
            else
            {
                e.Cancel = false;
                //errorProvider1.SetError(txtUserName, "");
            }
        }

        private void maskedPassword_Validating(object sender, CancelEventArgs e)
        {

        }

        private void maskedConfirm_Validating(object sender, CancelEventArgs e)
        {

        }


    }
}
