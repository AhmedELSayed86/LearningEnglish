using Business;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LearningEnglish.Windows.Users
{
    public partial class frmLoginWindow : Form
    {
        public frmLoginWindow()
        {
            InitializeComponent();
        }

        private void btnExite_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text.Trim();
            string password = txtPassword.Text.Trim();

            if(string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("يرجى إدخال اسم المستخدم وكلمة المرور.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            await CheckLoginAsync(username, password);
        }

        private async Task CheckLoginAsync(string username, string password)
        {
            try
            {
                // Await the async method that returns a clsUser instance.
                // Do NOT use 'using' on a non-IDisposable type and avoid ContinueWith for UI flow.
                var user = await clsUser.GetByUserNameAndUserPasswordAsync(username, password);

                if(user != null)
                {
                    // تسجيل الدخول ناجح
                    //MessageBox.Show("تم تسجيل الدخول بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // يمكنك فتح النافذة الرئيسية هنا
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    // تسجيل الدخول فشل
                    MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch(Exception ex)
            {
                // Show the error instead of rethrowing to avoid crashing the UI thread.
                MessageBox.Show($"حدث خطأ أثناء محاولة تسجيل الدخول: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
 
    }
}
