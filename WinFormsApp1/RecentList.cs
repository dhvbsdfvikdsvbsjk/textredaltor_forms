using System.IO;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1
{
    public class RecentList
    {
        private const int MaxItems = 5;
        private readonly string filePath = "recent.txt";
        public List<string> Files { get; private set; } = new();

        public void Add(string file)
        {
            Files.Remove(file);
            Files.Insert(0, file);
            if (Files.Count > MaxItems)
                Files.RemoveAt(MaxItems);
            SaveData();
        }

        public void SaveData()
        {
            File.WriteAllLines(filePath, Files);
        }

        public void LoadData()
        {
            if (File.Exists(filePath))
                Files = new List<string>(File.ReadAllLines(filePath));
        }
    }
}
