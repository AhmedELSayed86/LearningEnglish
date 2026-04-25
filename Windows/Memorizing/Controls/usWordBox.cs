using System;
using System.Drawing;
using System.Windows.Forms;

namespace LearningEnglish.Windows.Memorizing.Controls
{
    public partial class usWordBox : UserControl
    {
        private readonly string _text = "";
        public int Counter = 0;
        public bool _IsCorect ;
        public string _RongText = "";

        private string _CurrentString { get; set; }
        private usCharBox _CurrentCharBox { get; set; }
        public class TraficLightEventArgs : EventArgs
        {
            public bool IsCorect { get; }
            public string RongText { get; }

            public TraficLightEventArgs(bool IsCorect, string RongText)
            {
                this.IsCorect = IsCorect;
                this.RongText = RongText;
            }
        }

        public usWordBox(string text)
        {
            InitializeComponent();
            _text = text;
        }

        public event EventHandler<TraficLightEventArgs> OnStringAdded;

        public void RaiseStringAdded()
        {
            RaiseStringAdded(new TraficLightEventArgs(_IsCorect, _RongText));
        }

        protected virtual void RaiseStringAdded(TraficLightEventArgs e)
        {
            OnStringAdded?.Invoke(this, e);
        }

        private void usWordBox_Load(object sender, EventArgs e)
        {
            Drowing(_text);
        }

        private void Drowing(string text)
        {
            usCharBox[] Char = new usCharBox[text.Length];

            for(int i = 0; i < Char.Length; i++)
            {
                //  Point(60 * i, 0)تشير الى الموقع, Size = new Size(44, 56) تشير الى الطول والعرض};
                Char[i] = new usCharBox() { Location = new Point(65 * i, 0), Size = new Size(44, 56) };
                Char[i].Name = $"CharBox_{i}";
                Char[i].OnCharAdded += ONCharAdded;
            }

            foreach(usCharBox word in Char)
            {
                this.Controls.Add(word);
            }

            CheckBox checkBox = new CheckBox
            {
                Name = "checkBox",
                Location = new Point(65 * text.Length, 0),
                Size = new Size(49, 56),
                Text = Counter.ToString(),
                ForeColor = Color.White,
                Font = new Font("Times New Roman", 14, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                AutoCheck = false,

                TabStop = false
            };
            checkBox.MouseDown += (s, e) => { };

            this.Controls.Add(checkBox);
        }

        private void ONCharAdded(object sender, usCharBox.TraficLightEventArgs e)
        {
            //_CurrentCharBox = sender as usCharBox;
            _CurrentString += e.CurrentChar.ToString();

           // RaiseStringAdded();

            //MessageBox.Show($"Current String: {_CurrentString},\n Length: {_Length},\n Current CharBox: {_CurrentCharBox.Name}");
            ChecWord();
        }

        private void ChecWord()
        {
            if(_CurrentString.ToLower() == _text.ToLower())
            {
                _IsCorect = true;

                if(this.Controls["checkBox"] is CheckBox checkBox1)
                {
                    checkBox1.TabStop = false;
                    checkBox1.Enabled = true;
                    checkBox1.Checked = true;
                    checkBox1.ForeColor = Color.Lime;
                }
                RaiseStringAdded();
            }
            else if(_CurrentString.Length == _text.Length)
            {
                _IsCorect = false;
                _RongText = _text;
                if(this.Controls["checkBox"] is CheckBox checkBox1)
                {
                    checkBox1.TabStop = false;
                    checkBox1.Checked = false;
                    checkBox1.ForeColor = Color.Red;
                }
                RaiseStringAdded();
            }
          
        }
    }
}
