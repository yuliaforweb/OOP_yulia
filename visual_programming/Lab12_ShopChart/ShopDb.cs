using Microsoft.Data.Sqlite;
using System.Data;

namespace Lab12_ShopChart;

public record FieldDef(string Name, string SqlType, string Note);

// Робота з базою даних SQLite через ADO.NET (замість MS Access/OleDb)
public class ShopDb
{
    public const string Table = "Товари";

    // структура таблиці: 8 полів (цілі, дійсні, текстові)
    public static readonly FieldDef[] Fields =
    {
        new("Код", "INTEGER PRIMARY KEY AUTOINCREMENT", "ціле, первинний ключ, лічильник"),
        new("Назва", "TEXT NOT NULL", "текст"),
        new("Категорія", "TEXT", "текст"),
        new("Кількість", "INTEGER", "ціле"),
        new("Рік_випуску", "INTEGER", "ціле"),
        new("Ціна", "REAL", "число з плаваючою комою"),
        new("Вага_кг", "REAL", "число з плаваючою комою"),
        new("Постачальник", "TEXT", "текст")
    };

    public string Path { get; }
    private string Cs => $"Data Source={Path}";

    public ShopDb(string path) => Path = path;

    public bool FileExists => File.Exists(Path);

    public void CreateFile()
    {
        if (File.Exists(Path)) File.Delete(Path);
        using var c = Open();      // підключення створює порожній файл БД
    }

    public SqliteConnection Open() { var c = new SqliteConnection(Cs); c.Open(); return c; }

    public static string BuildCreateSql() =>
        $"CREATE TABLE IF NOT EXISTS [{Table}] (" + string.Join(", ", Fields.Select(f => $"[{f.Name}] {f.SqlType}")) + ")";

    public string CreateTable()
    {
        string sql = BuildCreateSql();
        using var c = Open();
        using var cmd = c.CreateCommand(); cmd.CommandText = sql; cmd.ExecuteNonQuery();
        cmd.CommandText = $"CREATE UNIQUE INDEX IF NOT EXISTS ux_name ON [{Table}] ([Назва])";   // унікальні назви
        cmd.ExecuteNonQuery();
        return sql;
    }

    // повертає false, якщо запис із такою назвою вже є
    public bool TryInsert(string name, string cat, int qty, int year, double price, double weight, string supplier)
    {
        using (var c = Open())
        using (var cmd = c.CreateCommand())
        {
            cmd.CommandText = $"SELECT COUNT(*) FROM [{Table}] WHERE [Назва] = $n";
            cmd.Parameters.AddWithValue("$n", name);
            if ((long)cmd.ExecuteScalar()! > 0) return false;
        }
        Insert(name, cat, qty, year, price, weight, supplier);
        return true;
    }

    public int Insert(string name, string cat, int qty, int year, double price, double weight, string supplier)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = $"INSERT INTO [{Table}] ([Назва],[Категорія],[Кількість],[Рік_випуску],[Ціна],[Вага_кг],[Постачальник]) VALUES ($n,$c,$q,$y,$p,$w,$s); SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("$n", name); cmd.Parameters.AddWithValue("$c", cat);
        cmd.Parameters.AddWithValue("$q", qty); cmd.Parameters.AddWithValue("$y", year);
        cmd.Parameters.AddWithValue("$p", price); cmd.Parameters.AddWithValue("$w", weight);
        cmd.Parameters.AddWithValue("$s", supplier);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public DataTable Query(string sql, params (string, object)[] args)
    {
        using var c = Open();
        using var cmd = c.CreateCommand(); cmd.CommandText = sql;
        foreach (var (k, v) in args) cmd.Parameters.AddWithValue(k, v);
        using var r = cmd.ExecuteReader();
        var t = new DataTable(); t.Load(r);
        return t;
    }

    public DataTable SelectAll() => Query($"SELECT * FROM [{Table}] ORDER BY [Код]");

    // структура таблиці, прочитана із самої БД (PRAGMA table_info)
    public DataTable ReadStructure() => Query($"SELECT cid AS '№', name AS 'Поле', type AS 'Тип', pk AS 'Ключ' FROM pragma_table_info('{Table}')");

    public int Execute(string sql, params (string, object)[] args)
    {
        using var c = Open();
        using var cmd = c.CreateCommand(); cmd.CommandText = sql;
        foreach (var (k, v) in args) cmd.Parameters.AddWithValue(k, v);
        return cmd.ExecuteNonQuery();
    }

    public long Count() { using var c = Open(); using var cmd = c.CreateCommand(); cmd.CommandText = $"SELECT COUNT(*) FROM [{Table}]"; return (long)cmd.ExecuteScalar()!; }
}
