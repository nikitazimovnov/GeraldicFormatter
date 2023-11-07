using System;
using System.IO;
using System.Text;

namespace Processing
{
    public static class CsvProcessing
    {
        private const int COLUMNS_COUNT = 9;

        public static string[] Read(string fPath)
        {
            if (!File.Exists(fPath))
            {
                throw new ArgumentException("Файл по переданному пути не существует.");
            }

            try
            {
                var splitedText = File.ReadAllText(fPath, Encoding.UTF8).Split(new string[] { "\";", ";\"" }, StringSplitOptions.None)[(COLUMNS_COUNT * 2)..];
                var lines = new string[splitedText.Length / COLUMNS_COUNT];

                int count = 0;
                int index = 0;

                var sb = new StringBuilder(string.Empty);
                foreach (var item in splitedText)
                {
                    sb.Append(item);
                    sb.Append("\";");

                    if (++count % COLUMNS_COUNT == 0)
                    {
                        count = 0;
                        lines[index++] = sb.ToString();
                        sb = new StringBuilder(string.Empty);
                    }
                }
                return lines;
            }
            catch
            {
                throw new ArgumentException("Ошибка при чтении файла.");
            }
        }

        public static void Write(string line, string nPath)
        {
            try
            {
                using var sw = new StreamWriter(new FileStream(nPath, FileMode.OpenOrCreate, FileAccess.Write, FileShare.None), Encoding.UTF8);
                sw.WriteLine(line);
            }
            catch
            {
                throw new ArgumentException("Некорректный путь к файлу.");
            }
        }

        public static void Write(string[] lines, string fPath)
        {
            try
            {
                using var sw = new StreamWriter(new FileStream(fPath, FileMode.Create, FileAccess.Write, FileShare.None), Encoding.UTF8);

                foreach (var item in lines)
                {
                    sw.WriteLine(item);
                }
            }
            catch
            {
                throw new ArgumentException("Некорректный путь к файлу.");
            }
        }
    }
}
