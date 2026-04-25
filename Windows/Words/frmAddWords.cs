using Business;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LearningEnglish.Windows.Words
{
    public partial class frmAddWords : Form
    {
        private List<clsMeaning> _meaningsList = new List<clsMeaning>();

        public delegate void DataBackEventHandler(); 

        public event DataBackEventHandler OpenHome;
        public event DataBackEventHandler DataBack;

        public frmAddWords(int WordID)
        {
            InitializeComponent();

            this.Load += async (s, e) => await LoadLanguagesAsync();
            btnSave.Click += async (s, e) => await SaveWordAsync();
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
        }

        private async Task LoadLanguagesAsync()
        {
            var languages = await clsLanguage.GetAllAsync();
            cboLanguage.DataSource = languages;
            cboLanguage.DisplayMember = "LanguageName";
            cboLanguage.ValueMember = "LanguageID";
            if(cboLanguage.Items.Count > 0) cboLanguage.SelectedIndex = 0;
        }



        private void btnSave_Click(object sender, EventArgs e)
        {
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
            DataBack.Invoke();
        }

        private void frmAddWords_Load(object sender, EventArgs e)
        {

        }

        private async Task SaveWordAsync()
        {
            if(string.IsNullOrWhiteSpace(txtWordText.Text))
            {
                MessageBox.Show("الرجاء إدخال الكلمة", "تنبيه");
                return;
            }

            var meaningsList = new List<Meaning>();
            //foreach(ucMeaningEntry ctrl in flowMeanings.Controls)
            //{
            //    var meaning = ctrl.GetMeaning();
            //    if(!string.IsNullOrWhiteSpace(meaning.MeaningText))
            //        meaningsList.Add(meaning);
            //}

            if(meaningsList.Count == 0)
            {
                MessageBox.Show("يجب إضافة معنى واحد على الأقل", "تنبيه");
                return;
            }

            var newWord = new Word
            {
                WordText = txtWordText.Text.Trim(),
                LanguageID = (int)cboLanguage.SelectedValue,
                Notes = ""
            };

            //var wordRepo = new DataAccess.Repositories.WordRepository();
            //var meaningRepo = new DataAccess.Repositories.MeaningRepository();
            //var conn = new DataAccess.clsDataAccessSettings().CreateConnection();

            //using(conn)
            //{
            //    await conn.OpenAsync();
            //    using(var trans = conn.BeginTransaction())
            //    {
            //        try
            //        {
            //            int WordID = await wordRepo.SaveAsync(newWord, trans);
            //            foreach(var meaning in meaningsList)
            //            {
            //                meaning.WordID = WordID;
            //                await meaningRepo.SaveAsync(meaning, trans);
            //            }
            //            trans.Commit();
            //            MessageBox.Show("تم حفظ الكلمة ومعانيها بنجاح", "نجاح");
            //            this.DialogResult = DialogResult.OK;
            //            this.Close();
            //        }
            //        catch(Exception ex)
            //        {
            //            trans.Rollback();
            //            MessageBox.Show($"خطأ: {ex.Message}", "خطأ");
            //        }
            //    }
            //}
        }

        private void frmAddWords_FormClosing(object sender, FormClosingEventArgs e)
        {
            OpenHome.Invoke();
        }
    }
}