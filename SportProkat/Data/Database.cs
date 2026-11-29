using System.Data;
using MySql.Data.MySqlClient;
using SportProkat.Models;

namespace SportProkat.Data;

public class Database
{
    private readonly AppSettings settings;
    private readonly UserSession session;

    public Database(AppSettings settings, UserSession session)
    {
        this.settings = settings;
        this.session = session;
    }

    public string ConnectionString(string login, string password) => new MySqlConnectionStringBuilder
    {
        Server = settings.Server,
        Port = settings.Port,
        Database = settings.Database,
        UserID = login,
        Password = password,
        CharacterSet = "utf8mb4",
        ConnectionTimeout = 8
    }.ConnectionString;

    public static DataTable ReadWith(string connectionString, string sql, params MySqlParameter[] parameters)
    {
        using var connection = new MySqlConnection(connectionString);
        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddRange(parameters);
        using var adapter = new MySqlDataAdapter(command);
        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }

    public static long ExecuteWith(string connectionString, string sql, params MySqlParameter[] parameters)
    {
        using var connection = new MySqlConnection(connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted);
        using var command = new MySqlCommand(sql, connection, transaction);
        command.Parameters.AddRange(parameters);
        command.ExecuteNonQuery();
        long id = command.LastInsertedId;
        transaction.Commit();
        return id;
    }

    public void CheckSession()
    {
        if (session.UserId == 0)
            throw new InvalidOperationException("Сначала выполните вход.");
        var profile = ReadWith(session.ConnectionString, "SELECT user_id,role FROM my_profile");
        if (profile.Rows.Count == 0)
            throw new InvalidOperationException("Доступ заблокирован. Выполните выход.");
        if (profile.Rows[0]["role"].ToString() != session.Role)
            throw new InvalidOperationException("Роль изменена. Войдите повторно.");
    }
    public DataTable Read(string sql, params MySqlParameter[] parameters)
    {
        CheckSession();
        return ReadWith(session.ConnectionString, sql, parameters);
    }
    public long Execute(string sql, params MySqlParameter[] parameters)
    {
        CheckSession();
        return ExecuteWith(session.ConnectionString, sql, parameters);
    }
    public static MySqlParameter P(string name, object? value) => new(name, value ?? DBNull.Value);
}
