using System;
using System.Windows.Forms;

namespace SchoolIS_Zotkin_24VP2
{
    public partial class StartForm : Form
    {
        private bool _mainFormOpened = false;

        public StartForm()
        {
            InitializeComponent();
        }

        private void OpenMainForm()
        {
            if (!_mainFormOpened)
            {
                _mainFormOpened = true;
                MainForm mainForm = new MainForm();
                mainForm.Show();
                this.Hide();
            }
        }

        private void StartForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_mainFormOpened && e.CloseReason == CloseReason.UserClosing)
            {
                OpenMainForm();
                e.Cancel = true;
            }
        }

        private void btnContinue_Click_1(object sender, EventArgs e)
        {
            OpenMainForm();
        }
    }
}