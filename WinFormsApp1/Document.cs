using System.IO;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1
{
    public class Document
    {
        public string Name { get; private set; }
        public bool BoolModified { get; set; }
        public RichTextBox TextBox { get; }

        public bool HasName => !string.IsNullOrEmpty(Name);
        public string StringShortName => HasName ? Path.GetFileName(Name) : "Без имени";

        public Document()
        {
            TextBox = new RichTextBox
            {
                Dock = DockStyle.Fill
            };
            TextBox.TextChanged += (s, e) => BoolModified = true;
        }

        public void Open(string fileName)
        {
            Name = fileName;
            TextBox.Text = File.ReadAllText(fileName);
            BoolModified = false;
        }

        public void Save()
        {
            File.WriteAllText(Name, TextBox.Text);
            BoolModified = false;
        }

        public void SaveAs(string fileName)
        {
            Name = fileName;
            Save();
        }
    }
}
