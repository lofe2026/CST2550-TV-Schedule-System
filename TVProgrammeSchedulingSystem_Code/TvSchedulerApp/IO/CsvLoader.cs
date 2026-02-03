using System;
using System.Globalization;
using System.IO;
using TvSchedulerApp.DataStructures;
using TvSchedulerApp.Models;

namespace TvSchedulerApp.IO
{
    public class CsvLoader
    {
        // CSV format:
        // ProgramId,Title,Channel,StartTime,EndTime,Genre,Description
        public DynamicArray<TvProgram> Load(string path)
        {
            if (!File.Exists(path)) throw new FileNotFoundException("CSV file not found.", path);

            var items = new DynamicArray<TvProgram>();

            using (var sr = new StreamReader(path))
            {
                string line;
                int lineNo = 0;

                while ((line = sr.ReadLine()) != null)
                {
                    lineNo++;
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    if (lineNo == 1 && line.StartsWith("ProgramId", StringComparison.OrdinalIgnoreCase))
                        continue;

                    string[] parts = SplitCsv(line);
                    if (parts.Length < 5) throw new FormatException($"Invalid CSV at line {lineNo}");

                    int id = int.Parse(parts[0].Trim());
                    string title = parts[1];
                    string channel = parts[2];

                    DateTime start = DateTime.Parse(parts[3], CultureInfo.InvariantCulture);
                    DateTime end = DateTime.Parse(parts[4], CultureInfo.InvariantCulture);

                    string genre = parts.Length > 5 ? parts[5] : "";
                    string desc = parts.Length > 6 ? parts[6] : "";

                    items.Add(new TvProgram(id, title, channel, start, end, genre, desc));
                }
            }

            return items;
        }

        // minimal CSV splitter (supports quoted fields)
        private string[] SplitCsv(string line)
        {
            var result = new DynamicArray<string>();
            bool inQuotes = false;
            string cur = "";

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    inQuotes = !inQuotes;
                    continue;
                }

                if (c == ',' && !inQuotes)
                {
                    result.Add(cur);
                    cur = "";
                }
                else
                {
                    cur += c;
                }
            }

            result.Add(cur);

            string[] arr = new string[result.Count];
            for (int i = 0; i < result.Count; i++) arr[i] = result[i];
            return arr;
        }
    }
}
