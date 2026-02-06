using MySql.Data.MySqlClient;
using System.Reflection;
using System.Text;

namespace Cracker.Scheduler;

public class SqlInitializer
{
    private static int value = 0;

    /// <summary>
    /// 执行init.sql文件中的SQL
    /// </summary>
    public static void ExecuteInitSql(string connectionString)
    {
        if (Interlocked.Increment(ref value) != 1) return;

        Assembly assembly = Assembly.GetExecutingAssembly();
        string? name = assembly.GetManifestResourceNames().FirstOrDefault(x => x.EndsWith("init.sql"));
        if (string.IsNullOrWhiteSpace(name)) return;

        using (var stream = assembly.GetManifestResourceStream(name))
        {
            if (stream == null)
            {
                throw new FileNotFoundException($"找不到内嵌资源: {name}");
            }

            using var reader = new StreamReader(stream, Encoding.UTF8);
            string sql = reader.ReadToEnd();

            using MySqlConnection conn = new MySqlConnection(connectionString);
            conn.Open();
            MySqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
            conn.Close();

            Console.WriteLine("定时任务数据库初始化完成");
        }
    }
}
