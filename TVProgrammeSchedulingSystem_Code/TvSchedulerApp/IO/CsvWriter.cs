using System.IO;
using TvSchedulerApp.DataStructures;
using TvSchedulerApp.Models;

namespace TvSchedulerApp.IO
{
    public class CsvWriter
    {
        public void Save(string path, DynamicArray<TvProgram> programs)
        {
            using (var sw = new StreamWriter(path))
            {
                sw.WriteLine("ProgramId,Title,Channel,StartTime,EndTime,Genre,Description");

                for (int i = 0; i < programs.Count; i++)
                {
                    var p = programs[i];
                    sw.WriteLine(
                        $"{p.ProgramId}," +
                        $"\"{Escape(p.Title)}\"," +
                        $"\"{Escape(p.Channel)}\"," +
                        $"{p.StartTime:yyyy-MM-dd HH:mm}," +
                        $"{p.EndTime:yyyy-MM-dd HH:mm}," +
                        $"\"{Escape(p.Genre)}\"," +
                        $"\"{Escape(p.Description)}\""
                    );
                }
            }
        }

        private string Escape(string s) => (s ?? "").Replace("\"", "\"\"");
    }
}
