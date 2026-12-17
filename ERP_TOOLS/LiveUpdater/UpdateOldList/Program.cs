using System;
using System.IO;
namespace UpdateOldList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string sFilePath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
            string sFileName = sFilePath + "\\OldVersion.txt";
            if (File.Exists(sFileName)) File.Delete(sFileName);
            string[] files = Directory.GetFiles(sFilePath);
            string res="";
            foreach (string item in files)
            {
                if(item.Contains("Setup Files"))
                {
                    string s1 = item.Replace("Setup Files", "-").Replace(".zip", "");
                    string s2 = s1.Substring(s1.IndexOf('-')+1);
                    if (s2 != "") res += s2.Trim() + ",";
                }
            }
            File.WriteAllText(sFileName, res);
        }
    }
}
