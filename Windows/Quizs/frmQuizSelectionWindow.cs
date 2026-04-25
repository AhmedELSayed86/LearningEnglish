using Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Domain.Models.Meaning;

namespace LearningEnglish.Windows.Quizs
{
    public partial class frmQuizSelectionWindow : Form
    {
        public frmQuizSelectionWindow()
        {
            InitializeComponent();
        }

        public Meaning GetMeaning()
        {
            return new Meaning
            {
                MeaningText = txtMeaning.Text,
                ExampleSentence = txtExample.Text,
                ExampleSentenceTranslation = txtExampleTrans.Text,
                //DifficultyLevel = ((enDifficultyLevel)cbDifficultyLevel.SelectedItem),
                GradeLevelMask = ((GradeItem)cbGrades.SelectedItem).Value,
                WordTypeOfSpeech = (enWordType)((WordTypeItem)cbWordTypes.SelectedItem).Value,
                IsCoreWord = chkIsCoreWord.Checked,
                Notes = txtNotes.Text
            };
        }

        public void LoadMeaning(Meaning meaning)
        {
            txtMeaning.Text = meaning.MeaningText;
            txtExample.Text = meaning.ExampleSentence;
            txtExampleTrans.Text = meaning.ExampleSentenceTranslation;
            //cbDifficultyLevel.SelectedItem = (enDifficultyLevel)meaning.DifficultyLevel;
            cbGrades.SelectedItem = new GradeItem("", meaning.GradeLevelMask);
            cbWordTypes.SelectedItem = new WordTypeItem("", meaning.WordTypeOfSpeech);
            chkIsCoreWord.Checked = meaning.IsCoreWord;
            txtNotes.Text = meaning.Notes;
        }

        private void LoadGrades()
        {
            List<GradeItem> gradesList = new List<GradeItem>
            {
                new GradeItem("ابتدائي - الصف الأول", enGradeMask.Primary1),
                new GradeItem("ابتدائي - الصف الثاني", enGradeMask.Primary2),
                new GradeItem("ابتدائي - الصف الثالث", enGradeMask.Primary3),
                new GradeItem("ابتدائي - الصف الرابع", enGradeMask.Primary4),
                new GradeItem("ابتدائي - الصف الخامس", enGradeMask.Primary5),
                new GradeItem("ابتدائي - الصف السادس", enGradeMask.Primary6),
                new GradeItem("إعدادي - الصف الأول", enGradeMask.Preparatory1),
                new GradeItem("إعدادي - الصف الثاني", enGradeMask.Preparatory2),
                new GradeItem("إعدادي - الصف الثالث", enGradeMask.Preparatory3),
                new GradeItem("ثانوي عام - الصف الأول", enGradeMask.Secondary1),
                new GradeItem("ثانوي عام - الصف الثاني", enGradeMask.Secondary2),
                new GradeItem("ثانوي عام - الصف الثالث", enGradeMask.Secondary3),
                new GradeItem("ثانوي تجاري - الصف الأول", enGradeMask.Commercial1),
                new GradeItem("ثانوي تجاري - الصف الثاني", enGradeMask.Commercial2),
                new GradeItem("ثانوي تجاري - الصف الثالث", enGradeMask.Commercial3),
                new GradeItem("ثانوي صناعي - الصف الأول", enGradeMask.Industrial1),
                new GradeItem("ثانوي صناعي - الصف الثاني", enGradeMask.Industrial2),
                new GradeItem("ثانوي صناعي - الصف الثالث", enGradeMask.Industrial3),
                new GradeItem("مستوى رفيع (نموذجي او لغات)", enGradeMask.HighLevel)
             };

            cbGrades.DataSource = gradesList;
            cbGrades.DisplayMember = "NameAr"; // ما يظهر للمستخدم
            cbGrades.ValueMember = "Value";    // القيمة البرمجية خلف الكواليس
        }

        private void LoadDifficultys()
        {
            cbDifficultyLevel.Items.AddRange(new object[]
            {
                new DifficultyItem(enDifficultyLevel.VeryEasy, "سهل جداً"),
                new DifficultyItem(enDifficultyLevel.Easy, "سهل"),
                new DifficultyItem(enDifficultyLevel.Normal, "متوسط"),
                new DifficultyItem(enDifficultyLevel.Hard, "صعب"),
                new DifficultyItem(enDifficultyLevel.VeryHard, "صعب جداً"),
                new DifficultyItem(enDifficultyLevel.Mastery, "مستوى الاحتراف")
             });
            cbDifficultyLevel.DisplayMember = "NameAr"; // ما يظهر للمستخدم
            cbDifficultyLevel.ValueMember = "Value";    // القيمة البرمجية خلف الكواليس    
        }

        private void LoadWordTypes()
        {
            List<WordTypeItem> typeList = new List<WordTypeItem>
            {
                new WordTypeItem("اسم (Noun)", enWordType.Noun),
                new WordTypeItem("فعل (Verb)", enWordType.Verb),
                new WordTypeItem("صفة (Adjective)", enWordType.Adjective),
                new WordTypeItem("ظرف/حال (Adverb)", enWordType.Adverb),
                new WordTypeItem("ضمير (Pronoun)", enWordType.Pronoun),
                new WordTypeItem("حرف جر (Preposition)", enWordType.Preposition),
                new WordTypeItem("أداة ربط (Conjunction)", enWordType.Conjunction),
                new WordTypeItem("صيغة تعجب (Interjection)", enWordType.Interjection)
            };

            cbWordTypes.DataSource = typeList;
            cbWordTypes.DisplayMember = "NameAr";
            cbWordTypes.ValueMember = "Value";
        }

        private void ucMeaningEntry_Load(object sender, System.EventArgs e)
        {
            LoadWordTypes();
            LoadGrades();
            LoadDifficultys();
        }
    }

    public class DifficultyItem
    {
        public enDifficultyLevel Value { get; set; }
        public string NameAr { get; set; }

        public DifficultyItem(enDifficultyLevel value, string nameAr)
        {
            Value = value;
            NameAr = nameAr;
        }

        // هذه الدالة هي ما سيظهره الكومبو بوكس للمستخدم
        public override string ToString() => NameAr;
    }
}
