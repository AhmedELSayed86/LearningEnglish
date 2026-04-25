using Business;
using Domain.DTO;
using LearningEnglish.Windows.Memorizing;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LearningEnglish.Windows.Words
{
    public partial class frmListWord : Form
    {
        public delegate void DataBackEventHandler();

        public event DataBackEventHandler OpenHome;
        public frmListWord()
        {
            InitializeComponent();
        }

        private async void frmListWord_Load(object sender, EventArgs e)
        {
            await LoadWordsAsync();
        }

        private async Task LoadWordsAsync()
        {
            try
            {
                progressBar.Visible = true;
                lblStatus.Text = "جاري التحميل...";
                dgvWords.DataSource = null; // مسح البيانات القديمة 

                // استخدام طبقة Business 
                List<MeaningWordDTO> wordsWithMeanings = await clsMeaning.GetMeaningsByWordTextAsync(txtWord.Text);

                // جلب اللغات عبر clsLanguage
                //var languages = await clsLanguage.GetAllAsync();
                //var langDict = new System.Collections.Generic.Dictionary<int, string>();
                //foreach(var lang in languages)
                //    langDict[lang.LanguageID] = lang.LanguageName;

                //foreach(var wm in wordsWithMeanings)
                //{
                //    string langName = langDict.ContainsKey(wm.Word.languageID) ? langDict[wm.Word.languageID] : "غير معروف";
                //    dgvWords.Rows.Add(
                //        wm.Word.WordID,
                //        wm.Word.WordText,
                //        langName,
                //        wm.MeaningsSummary,
                //        wm.Word.Notes
                //    );
                //}
                dgvWords.DataSource = wordsWithMeanings;

                SetupGridColumns(); // ✅ استدعاء بعد ربط البيانات مباشرة

                lblStatus.Text = $"تم تحميل {wordsWithMeanings.Count} كلمة";
            }
            catch(Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                progressBar.Visible = false;
            }
        }

        private void SetupGridColumns()
        {
            dgvWords.AutoGenerateColumns = false;

            // --- إخفاء أعمدة ---
            dgvWords.Columns["WordID"].Visible = false;
            dgvWords.Columns["MeaningID"].Visible = false;


            // --- ترتيب الأعمدة بالـ DisplayIndex ---
            dgvWords.Columns["WordID"].DisplayIndex = 0;
            dgvWords.Columns["MeaningID"].DisplayIndex = 1;
            dgvWords.Columns["WordText"].DisplayIndex = 2;
            dgvWords.Columns["ExampleSentence"].DisplayIndex = 3;
            dgvWords.Columns["WordTypeOfSpeech"].DisplayIndex = 4;
            dgvWords.Columns["IsCoreWord"].DisplayIndex = 5;
            dgvWords.Columns["MeaningText"].DisplayIndex = 6;
            dgvWords.Columns["GradeLevelDescription"].DisplayIndex = 7;
            dgvWords.Columns["LanguageName"].DisplayIndex = 8;
            dgvWords.Columns["ExampleSentenceTranslation"].DisplayIndex = 9;

            // --- تغيير العناوين ---
            dgvWords.Columns["WordText"].HeaderText = "الكلمة";
            dgvWords.Columns["LanguageName"].HeaderText = "اللغة";
            dgvWords.Columns["GradeLevelDescription"].HeaderText = "الصف";
            dgvWords.Columns["WordTypeOfSpeech"].HeaderText = "نوع الكلمة";
            dgvWords.Columns["MeaningText"].HeaderText = "المعنى";
            dgvWords.Columns["IsCoreWord"].HeaderText = "كلمة أساسية";
            dgvWords.Columns["ExampleSentence"].HeaderText = "مثال";
            dgvWords.Columns["ExampleSentenceTranslation"].HeaderText = "ترجمة المثال";

            // --- ضبط العرض ---
            //dgvWords.Columns["WordText"].Width = 120;
            //dgvWords.Columns["LanguageName"].Width = 80;
            //dgvWords.Columns["GradeLevelDescription"].Width = 80;
            //dgvWords.Columns["MeaningText"].Width = 250;
            //dgvWords.Columns["IsCoreWord"].Width = 80;
            //dgvWords.Columns["ExampleSentence"].Width=200;
        }

        private async Task OpenAddWordForm()
        {
            var addForm = new frmAddWords(-1);
            if(addForm.ShowDialog() == DialogResult.OK)
            {
                await LoadWordsAsync(); // تحديث القائمة بعد الإضافة
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadWordsAsync();
        }

        private void frmListWord_FormClosing(object sender, FormClosingEventArgs e)
        {
            OpenHome.Invoke();
        }

        private void btnStartMemorization_Click(object sender, EventArgs e)
        {
            try
            {
                if(dgvWords.CurrentRow?.Cells["WordText"]?.Value != null)
                {
                    string value = dgvWords.CurrentRow.Cells["WordText"].Value.ToString();

                    frmWritingMemorization memorizationForm = new frmWritingMemorization(value);
                    memorizationForm.ShowDialog();
                }
                else
                {
                    // التعامل مع الحالة الفارغة أو عدم وجود صف محدد
                }
            }
            catch(Exception ex)
            {
            }


        }
    }
}
