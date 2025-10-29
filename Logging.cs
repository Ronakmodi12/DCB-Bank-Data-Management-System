using System;
using System.IO;

namespace RBI_DataEntry
{
    public class Logging
    {
        private readonly static object locker;

        static Logging()
        {
            Logging.locker = new object();
        }

        public Logging()
        {
        }

        public static void WriteToLog(string message)
        {
            lock (Logging.locker)
            {
                DateTime today = DateTime.Today;
                StreamWriter SW = File.AppendText(string.Concat("logs\\", today.ToString("dd-MM-yyyy"), ".logs"));
                today = DateTime.Now;
                SW.WriteLine(string.Concat(today.ToString("dd-MM-yyyy-HH-mm-ss.ffff"), " > ", message));
                SW.Close();
            }
        }
    }
}