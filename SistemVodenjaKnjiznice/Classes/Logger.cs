using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemVodenjaKnjiznice.Classes
{
    internal static class Logger
    {
        private static readonly string filePath = @"log.txt";

        public static void Log(string message)
        {
            FileStream fileStream = null;

            if (!File.Exists(filePath))
            {
                fileStream = File.Create(filePath);
                fileStream.Close();
            }

            fileStream = File.Open(filePath, FileMode.Append, FileAccess.Write);
            StreamWriter streamWriter = new StreamWriter(fileStream, Encoding.UTF8);
            streamWriter.WriteLine(DateTime.Now + " - " + message);
            streamWriter.Close();
        }

        public static void Error(string message)
        {
            FileStream fileStream = null;

            if (!File.Exists(filePath))
            {
                fileStream = File.Create(filePath);
                fileStream.Close();
            }

            fileStream = File.Open(filePath, FileMode.Append, FileAccess.Write);
            StreamWriter streamWriter = new StreamWriter(fileStream, Encoding.UTF8);
            streamWriter.WriteLine(DateTime.Now + " - ERROR: " + message);
            streamWriter.Close();
        }
    }
}
