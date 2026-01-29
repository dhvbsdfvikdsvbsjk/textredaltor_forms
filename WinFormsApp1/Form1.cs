using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private Editor editor;

        public Form1()
        {
            InitializeComponent();
            editor = new Editor(tabControl1, recentToolStripMenuItem);
            editor.NewDoc();
        }
        private void newToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            editor.NewDoc();
        }

        private void openToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            editor.OpenDoc();
        }

        private void saveToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            editor.SaveDoc();
        }

        private void saveAsToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            editor.SaveDocAs();
        }

        private void closeToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            editor.CloseActiveDoc();
        }

        private void exitToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Close();
        }
    }
}
