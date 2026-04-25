using LearningEnglish.Windows.Memorizing.Controls;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LearningEnglish.Windows.Memorizing
{
    public partial class frmWritingMemorization : Form
    {
        public delegate void OpenHomeEventHandler();
        public event OpenHomeEventHandler OpenHome;

        string _text = "0";
        public frmWritingMemorization(string text)
        {
            InitializeComponent();
            _text = text;
        }

        private void frmWritingMemorization_Load(object sender, EventArgs e)
        {
            // 1. تحديد عدد الصفوف بـ 10
            dataGridView1.RowCount = 10;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            AddRepetitionWords(_text);
        }

        private void AddRepetitionWords(string text)
        {
            if(string.IsNullOrWhiteSpace(txtRepetition.Text))
            {
                MessageBox.Show("Please enter a valid repetition value.");
                return;
            }

            if(!int.TryParse(txtRepetition.Text, out int repetition))
            {
                MessageBox.Show("Please enter a valid number for repetition.");
                return;
            }
            RepetitionWordBox(text, repetition);
        }

        private void RepetitionWordBox(string text, int Repetition)
        {
            DrowWordBox(text, Repetition);
        }

        private void DrowWordBox(string text, int Repetition)
        {
            usWordBox[] wordBoxs = new usWordBox[Repetition];

            for(int i = 0; i < wordBoxs.Length; i++)
            {
                wordBoxs[i] = new usWordBox(text)
                {
                    Location = new Point(10, 48 * i + 10),// الموقع
                    Size = new Size(45 * text.Length, 66),// الطول والعرض
                    Counter = i + 1
                };
                wordBoxs[i].OnStringAdded += OnStringAdded;
                panelWords.Controls.Add(wordBoxs[i]);
            }
        }

        private void OnStringAdded(object sender, usWordBox.TraficLightEventArgs e)
        {
            //e.RongText; // النص الخطأ الذي تم إدخاله
            if(e.IsCorect)
            {
                txtTrue.Text = (int.Parse(txtTrue.Text) + 1).ToString();
            }
            else if(!e.IsCorect)
            {
               txtRong.Text = (int.Parse(txtRong.Text) + 1).ToString();
            }
        }

        private void frmWritingMemorization_FormClosing(object sender, FormClosingEventArgs e)
        {
            // OpenHome.Invoke();
        }

        private void txtRepetition_TextChanged(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtRepetition.Text))
            {
                MessageBox.Show("من فضلك ادخل قيمة صحيحة اكبر من او يساوي 10.");
                return;
            }
            else if(!int.TryParse(txtRepetition.Text, out int repetition))
            {
                if(repetition < 10)
                {
                    MessageBox.Show("من فضلك ادخل قيمة صحيحة اكبر من او يساوي 10.");
                    return;
                }
            }
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            var boxes = panelWords.Controls.OfType<usWordBox>().ToArray();
            foreach(var box in boxes)
            {
                panelWords.Controls.Remove(box);
                box.Dispose();
            }
        }
    }
}
