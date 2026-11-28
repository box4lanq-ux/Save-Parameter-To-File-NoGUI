using System;


namespace SaveItToFile_NoGUI
{
    public static class SaveToFile
    {
        public static void Save(string path, string[] lines)
        {
            using (System.IO.StreamWriter file = new System.IO.StreamWriter(path, true))
            {
                foreach (var line in lines)
                {
                    file.WriteLine(  
                        string.Format("{0};{1};{2}",
                        DateTime.Now,
                        System.Security.Principal.WindowsIdentity.GetCurrent().Name,
                        line));
                }
            }
        }
    }
}
