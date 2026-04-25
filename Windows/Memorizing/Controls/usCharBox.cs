using LearningEnglish.Helper;
using System;
using System.Windows.Forms;

namespace LearningEnglish.Windows.Memorizing.Controls
{
    public partial class usCharBox : UserControl
    {
        private bool _ReadOnly = false;
        private char _CurrentChar { get; set; }
        public class TraficLightEventArgs : EventArgs
        {
            public char CurrentChar { get; }

            public TraficLightEventArgs(char CurrentChar)
            {
                this.CurrentChar = CurrentChar;
            }
        }

        public usCharBox()
        {
            InitializeComponent();
        }

        public event EventHandler<TraficLightEventArgs> OnCharAdded;

        public void RaiseCharAdded()
        {
            RaiseCharAdded(new TraficLightEventArgs(_CurrentChar));
        }

        protected virtual void RaiseCharAdded(TraficLightEventArgs e)
        {
            OnCharAdded?.Invoke(this, e);
        }

        private void txtChar_TextChanged(object sender, EventArgs e)
        {
            if(sender is TextBox tb && tb.Text.Length == 1)
            {
                SendKeys.Send("{TAB}"); // move to next box when a character is typed
                txtChar.ReadOnly = true;
            }
        }

        private void txtChar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == (char)Keys.Back)
            {
                SendKeys.Send("+{TAB}");
            }
        }

        private void txtChar_KeyDown(object sender, KeyEventArgs e)
        {
            // Accept letters (A-Z).
            if((e.KeyCode >= Keys.A && e.KeyCode <= Keys.Z))
            {
                if(e.KeyCode >= Keys.A && e.KeyCode <= Keys.Z)
                {
                    _CurrentChar = (char)('A' + (e.KeyCode - Keys.A));
                    RaiseCharAdded();
                }
            }
        }

        private void usCharBox_Load(object sender, EventArgs e)
        { 
            FontHelper.ApplyAndika(txtChar, 24f);  
        }
    }
}
