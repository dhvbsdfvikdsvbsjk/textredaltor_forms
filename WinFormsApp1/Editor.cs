using System.IO;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1
{
    public class Editor
    {
        private TabControl tabControl;
        private ToolStripMenuItem recentMenu;
        private RecentList recentList = new();

        public Editor(TabControl tabControl, ToolStripMenuItem recentMenu)
        {
            this.tabControl = tabControl;
            this.recentMenu = recentMenu;
            recentList.LoadData();
            UpdateRecentMenu();
        }

        public void NewDoc()
        {
            var doc = new Document();
            AddTab(doc);
        }

        public void OpenDoc()
        {
            using OpenFileDialog ofd = new();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                if (DocOpened(ofd.FileName)) return;

                var doc = new Document();
                doc.Open(ofd.FileName);
                AddTab(doc);

                recentList.Add(ofd.FileName);
                UpdateRecentMenu();
            }
        }

        public void SaveDoc()
        {
            var doc = GetActiveDocument();
            if (doc == null) return;

            if (doc.HasName)
                doc.Save();
            else
                SaveDocAs();
        }

        public void SaveDocAs()
        {
            var doc = GetActiveDocument();
            if (doc == null) return;

            using SaveFileDialog sfd = new();
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                doc.SaveAs(sfd.FileName);
                UpdateTabTitle();
                recentList.Add(sfd.FileName);
                UpdateRecentMenu();
            }
        }

        public void CloseActiveDoc()
        {
            var doc = GetActiveDocument();
            if (doc == null) return;

            if (doc.BoolModified)
            {
                var res = MessageBox.Show(
                    "Сохранить изменения?",
                    "Документ изменён",
                    MessageBoxButtons.YesNoCancel);

                if (res == DialogResult.Cancel) return;
                if (res == DialogResult.Yes) SaveDoc();
            }

            tabControl.TabPages.Remove(tabControl.SelectedTab);
        }

        public bool CloseAllDocs()
        {
            while (tabControl.TabPages.Count > 0)
            {
                tabControl.SelectedIndex = 0;
                CloseActiveDoc();
                if (tabControl.TabPages.Count > 0)
                    return false;
            }
            return true;
        }

        public bool DocOpened(string fileName)
        {
            foreach (TabPage tab in tabControl.TabPages)
                if (tab.Tag is Document d && d.Name == fileName)
                    return true;
            return false;
        }

        private void AddTab(Document doc)
        {
            TabPage tab = new TabPage(doc.StringShortName);
            tab.Tag = doc;

            RichTextBox rtb = doc.TextBox;
            tab.Controls.Add(rtb);

            tabControl.TabPages.Add(tab);
            tabControl.SelectedTab = tab;
        }

        private Document GetActiveDocument()
        {
            return tabControl.SelectedTab?.Tag as Document;
        }

        private void UpdateTabTitle()
        {
            if (tabControl.SelectedTab?.Tag is Document doc)
                tabControl.SelectedTab.Text = doc.StringShortName;
        }

        private void UpdateRecentMenu()
        {
            recentMenu.DropDownItems.Clear();
            for (int i = 0; i < recentList.Files.Count; i++)
            {
                int index = i;
                var item = new ToolStripMenuItem(recentList.Files[i]);
                item.Click += (s, e) => OpenRecent(index);
                recentMenu.DropDownItems.Add(item);
            }
        }

        private void OpenRecent(int index)
        {
            string file = recentList.Files[index];
            if (File.Exists(file))
            {
                var doc = new Document();
                doc.Open(file);
                AddTab(doc);
            }
        }
    }
}
