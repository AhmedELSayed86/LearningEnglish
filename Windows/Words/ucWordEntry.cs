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

namespace LearningEnglish.Windows.Words
{
    public partial class ucWordEntry : UserControl
    {
        public ucWordEntry()
        {
            InitializeComponent();
        }

        private void LoadLanguages()
        {
            cbLanguages.Items.AddRange(new object[]
            {    
                new LanguageItem("الإنجليزية", "EN"),
                new LanguageItem("الفرنسية", "FR"),
                new LanguageItem("الألمانية", "DE"),
                new LanguageItem("الإسبانية", "ES"),
                new LanguageItem("الإيطالية", "IT"),
                new LanguageItem("التركية", "TR"),
                new LanguageItem("الصينية", "ZH"),
                new LanguageItem("اليابانية", "JA"),
                new LanguageItem("الروسية", "RU")
            });
           
            // اختيار اللغة الأولى تلقائياً (اختياري)
            if(cbLanguages.Items.Count > 0) cbLanguages.SelectedIndex = 0;
        }

        private void ucWordEntry_Load(object sender, EventArgs e)
        {
            LoadLanguages();
        }
    }
}
