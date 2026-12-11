using Microsoft.Data.Sqlite;

namespace Lab08_SensorCards;

public record Reading(long Id, string Sensor, double Value, string Status, string Time);

// Шар доступу до бази даних SQLite
public class ReadingsDb
{
    private readonly string cs;

    public ReadingsDb(string path)
    {
        cs = $"Data Source={path}";
        using var c = Open();
        Exec(c, "CREATE TABLE IF NOT EXISTS Readings (Id INTEGER PRIMARY KEY AUTOINCREMENT, Sensor TEXT NOT NULL, Value REAL NOT NULL, Status TEXT NOT NULL, Time TEXT NOT NULL)");
    }

    private SqliteConnection Open() { var c = new SqliteConnection(cs); c.Open(); return c; }
    private static void Exec(SqliteConnection c, string sql) { using var cmd = c.CreateCommand(); cmd.CommandText = sql; cmd.ExecuteNonQuery(); }

    public void Insert(string sensor, double value, string status, DateTime time)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "INSERT INTO Readings (Sensor, Value, Status, Time) VALUES ($s, $v, $st, $t)";
        cmd.Parameters.AddWithValue("$s", sensor);
        cmd.Parameters.AddWithValue("$v", value);
        cmd.Parameters.AddWithValue("$st", status);
        cmd.Parameters.AddWithValue("$t", time.ToString("yyyy-MM-dd HH:mm:ss"));
        cmd.ExecuteNonQuery();
    }

    public List<Reading> Select(string? sensor = null)
    {
        var list = new List<Reading>();
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT Id, Sensor, Value, Status, Time FROM Readings" + (sensor == null ? "" : " WHERE Sensor = $s") + " ORDER BY Id DESC";
        if (sensor != null) cmd.Parameters.AddWithValue("$s", sensor);
        using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(new Reading(r.GetInt64(0), r.GetString(1), r.GetDouble(2), r.GetString(3), r.GetString(4)));
        return list;
    }

    public (int Count, double Avg, double Min, double Max) Stats(string sensor)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*), IFNULL(AVG(Value),0), IFNULL(MIN(Value),0), IFNULL(MAX(Value),0) FROM Readings WHERE Sensor = $s";
        cmd.Parameters.AddWithValue("$s", sensor);
        using var r = cmd.ExecuteReader();
        r.Read();
        return (r.GetInt32(0), r.GetDouble(1), r.GetDouble(2), r.GetDouble(3));
    }

    public void Clear() { using var c = Open(); Exec(c, "DELETE FROM Readings"); Exec(c, "DELETE FROM sqlite_sequence WHERE name = 'Readings'"); }
}
