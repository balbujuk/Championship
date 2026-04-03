using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
namespace EventReg.helpers
{
    public static class CsvHelper
    {
        public static List<string[]> Read(string path)
        {
            if (!File.Exists(path))
                return new List<string[]>();
            return File.ReadAllLines(path).Select(Line => Line.Split(',')).ToList();
        }
        public static void Append(string path, string line)
        {
            File.AppendAllText(path, line + Environment.NewLine);
        }

    }
}