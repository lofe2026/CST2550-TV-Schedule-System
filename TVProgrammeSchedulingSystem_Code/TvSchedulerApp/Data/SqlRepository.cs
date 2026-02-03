using System.Configuration;
using System.Data.SqlClient;
using TvSchedulerApp.DataStructures;
using TvSchedulerApp.Models;

namespace TvSchedulerApp.Data
{
    public class SqlRepository
    {
        private readonly string _connStr;

        public SqlRepository()
        {
            _connStr = ConfigurationManager.ConnectionStrings["TvSchedulerDb"].ConnectionString;
        }

        public DynamicArray<TvProgram> LoadAll()
        {
            var list = new DynamicArray<TvProgram>();

            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(
                "SELECT ProgramId, Title, Channel, StartTime, EndTime, Genre, Description FROM Programs", conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        int id = r.GetInt32(0);
                        string title = r.GetString(1);
                        string channel = r.GetString(2);
                        var start = r.GetDateTime(3);
                        var end = r.GetDateTime(4);
                        string genre = r.IsDBNull(5) ? "" : r.GetString(5);
                        string desc = r.IsDBNull(6) ? "" : r.GetString(6);

                        list.Add(new TvProgram(id, title, channel, start, end, genre, desc));
                    }
                }
            }

            return list;
        }

        public void ReplaceAll(DynamicArray<TvProgram> programs)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();

                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        using (var del = new SqlCommand("DELETE FROM Programs", conn, tx))
                            del.ExecuteNonQuery();

                        using (var ins = new SqlCommand(
                            "INSERT INTO Programs(ProgramId, Title, Channel, StartTime, EndTime, Genre, Description) " +
                            "VALUES (@id,@t,@c,@s,@e,@g,@d)", conn, tx))
                        {
                            ins.Parameters.Add("@id", System.Data.SqlDbType.Int);
                            ins.Parameters.Add("@t", System.Data.SqlDbType.NVarChar, 200);
                            ins.Parameters.Add("@c", System.Data.SqlDbType.NVarChar, 100);
                            ins.Parameters.Add("@s", System.Data.SqlDbType.DateTime);
                            ins.Parameters.Add("@e", System.Data.SqlDbType.DateTime);
                            ins.Parameters.Add("@g", System.Data.SqlDbType.NVarChar, 100);
                            ins.Parameters.Add("@d", System.Data.SqlDbType.NVarChar, 500);

                            for (int i = 0; i < programs.Count; i++)
                            {
                                var p = programs[i];
                                ins.Parameters["@id"].Value = p.ProgramId;
                                ins.Parameters["@t"].Value = p.Title;
                                ins.Parameters["@c"].Value = p.Channel;
                                ins.Parameters["@s"].Value = p.StartTime;
                                ins.Parameters["@e"].Value = p.EndTime;
                                ins.Parameters["@g"].Value = p.Genre;
                                ins.Parameters["@d"].Value = p.Description;
                                ins.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
