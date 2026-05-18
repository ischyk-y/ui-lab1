using System.Diagnostics;
using System.IO;

namespace WinFormsApp1.Services
{
    public class ResultFileService
    {
        private const string FileName = "survey_result.txt";

        public string SaveToDesktop(string content)
        {
            string path = Path.Combine(
                System.Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop),
                FileName
            );

            File.WriteAllText(path, content);
            return path;
        }

        public void Open(string path)
        {
            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        }
    }
}
