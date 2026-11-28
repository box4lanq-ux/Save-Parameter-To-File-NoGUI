using System;
using System.Diagnostics;


namespace SaveItToFile_NoGUI
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            
            string path =
                System.Reflection.Assembly.GetEntryAssembly().Location + ".log";

            try
            {
                SaveToFile.Save(path, args);
            }
            catch (Exception e)
            {
                Debug.Print("Error saving to file: {0}\n{1}", path, e.Message);
            }
        }
    }
}
