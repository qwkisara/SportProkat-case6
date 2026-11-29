using System.Text.RegularExpressions;
using SportProkat.Data;
using SportProkat.Models;
using static SportProkat.Data.Database;

namespace SportProkat.Services;

public class AccountService
{
    private readonly Database db;
    private readonly UserSession session;

    public AccountService(Database db, UserSession session)
    {
        this.db = db;
        this.session = session;
    }

    private void AdminOnly()
    {
        if (!session.IsAdmin)
            throw new Exception("Требуются права администратора.");
        db.CheckSession();
    }
    public void Add(string last, string first, string pat, string phone, string email, string login, string password, string role)
    {
        AdminOnly();
        AuthService.Validate(last, first, phone, email, login, password);
        if (!new[] { "Клиент", "Сотрудник пункта проката", "Мастер по ремонту", "Администратор" }.Contains(role))
            throw new Exception("Неизвестная роль.");
        string salt = Passwords.GetSalt();
        db.Execute("INSERT INTO users (last_name,first_name,patronymic,phone,email,login,pwd_hash,salt,role,is_active) VALUES (@last,@first,@pat,@phone,@email,@login,@hash,@salt,@role,0)",
            P("@last", last), P("@first", first), P("@pat", pat), P("@phone", phone), P("@email", SimpleCipher.Encrypt(email)), P("@login", login),
            P("@hash", Passwords.HashPassword(password, salt)), P("@salt", salt), P("@role", role));
    }
    public void Activate(int id, string password, string operatorLogin, string operatorPassword)
    {
        AdminOnly();
        var row = db.Read("SELECT login,role,is_active FROM users WHERE user_id=@id", P("@id", id)).Rows[0];
        string login = row["login"].ToString()!;
        if (Convert.ToBoolean(row["is_active"]))
            throw new Exception("Учётная запись уже активна.");
        if (!Regex.IsMatch(login, "^[A-Za-z0-9_]{3,32}$") || password.Length < 6)
            throw new Exception("Проверьте логин и пароль (не менее 6 символов).");
        string role = row["role"].ToString()! switch
        {
            "Клиент" => "client_role",
            "Сотрудник пункта проката" => "employee_role",
            "Мастер по ремонту" => "master_role",
            "Администратор" => "admin_role",
            _ => throw new Exception("Неизвестная роль.")
        };
        string connection = db.ConnectionString(operatorLogin, operatorPassword);
        // Служебный пароль используется только во время этой операции.
        using var server = new MySql.Data.MySqlClient.MySqlConnection(connection);
        server.Open();
        void Command(string sql, params MySql.Data.MySqlClient.MySqlParameter[] parameters)
        {
            using var command = new MySql.Data.MySqlClient.MySqlCommand(sql, server);
            command.Parameters.AddRange(parameters);
            command.ExecuteNonQuery();
        }
        Command($"CREATE USER '{login}'@'localhost' IDENTIFIED BY @password", P("@password", password));
        try
        {
            Command($"GRANT '{role}' TO '{login}'@'localhost'");
            Command($"SET DEFAULT ROLE '{role}' TO '{login}'@'localhost'");
            string salt = Passwords.GetSalt();
            db.Execute("UPDATE users SET salt=@salt,pwd_hash=@hash,is_active=1 WHERE user_id=@id",
                P("@salt", salt), P("@hash", Passwords.HashPassword(password, salt)), P("@id", id));
        }
        catch
        {
            Command($"DROP USER '{login}'@'localhost'");
            throw;
        }
    }
    public void SetBlocked(int id, bool blocked, string operatorLogin, string operatorPassword)
    {
        AdminOnly();
        if (id == session.UserId)
            throw new Exception("Нельзя заблокировать собственную учётную запись.");
        var row = db.Read("SELECT login FROM users WHERE user_id=@id", P("@id", id)).Rows[0];
        string login = row["login"].ToString()!;
        if (!Regex.IsMatch(login, "^[A-Za-z0-9_]{3,32}$"))
            throw new Exception("Некорректный логин.");
        string connection = db.ConnectionString(operatorLogin, operatorPassword);
        using var server = new MySql.Data.MySqlClient.MySqlConnection(connection);
        server.Open();
        void Lock(bool value)
        {
            using var command = new MySql.Data.MySqlClient.MySqlCommand($"ALTER USER '{login}'@'localhost' ACCOUNT " + (value ? "LOCK" : "UNLOCK"), server);
            command.ExecuteNonQuery();
        }
        Lock(blocked);
        try
        {
            db.Execute("UPDATE users SET is_active=@active WHERE user_id=@id", P("@active", !blocked), P("@id", id));
        }
        catch { Lock(!blocked); throw; }
    }

    public void ChangeRole(int id, string newRole, string operatorLogin, string operatorPassword)
    {
        AdminOnly();
        if (id == session.UserId)
            throw new Exception("Свою роль менять нельзя.");
        var row = db.Read("SELECT login,role,is_active FROM users WHERE user_id=@id", P("@id", id)).Rows[0];
        if (!Convert.ToBoolean(row["is_active"]))
            throw new Exception("Сначала активируйте или разблокируйте пользователя.");
        string login = row["login"].ToString()!;
        if (!Regex.IsMatch(login, "^[A-Za-z0-9_]{3,32}$"))
            throw new Exception("Некорректный логин.");
        string SqlRole(string role) => role switch
        {
            "Клиент" => "client_role",
            "Сотрудник пункта проката" => "employee_role",
            "Мастер по ремонту" => "master_role",
            "Администратор" => "admin_role",
            _ => throw new Exception("Неизвестная роль.")
        };
        string oldRole = row["role"].ToString()!;
        if (oldRole == newRole)
            return;
        if (oldRole == "Мастер по ремонту" && db.Read("SELECT repair_id FROM repairs WHERE user_id=@id AND status NOT IN ('Завершён','Ремонт невозможен') LIMIT 1", P("@id", id)).Rows.Count > 0)
            throw new Exception("Сначала завершите или переназначьте ремонты мастера.");
        if (oldRole == "Клиент" && db.Read("SELECT rental_id FROM rentals WHERE user_id=@id LIMIT 1", P("@id", id)).Rows.Count > 0)
            throw new Exception("У клиента есть история аренд. Для другой роли создайте отдельную учётную запись.");
        string previous = SqlRole(oldRole), next = SqlRole(newRole);
        using var server = new MySql.Data.MySqlClient.MySqlConnection(db.ConnectionString(operatorLogin, operatorPassword));
        server.Open();
        void Command(string sql)
        {
            using var command = new MySql.Data.MySqlClient.MySqlCommand(sql, server);
            command.ExecuteNonQuery();
        }
        Command($"GRANT '{next}' TO '{login}'@'localhost'");
        try
        {
            Command($"SET DEFAULT ROLE '{next}' TO '{login}'@'localhost'");
            Command($"REVOKE '{previous}' FROM '{login}'@'localhost'");
            db.Execute("UPDATE users SET role=@role WHERE user_id=@id", P("@role", newRole), P("@id", id));
        }
        catch
        {
            Command($"GRANT '{previous}' TO '{login}'@'localhost'");
            Command($"SET DEFAULT ROLE '{previous}' TO '{login}'@'localhost'");
            Command($"REVOKE '{next}' FROM '{login}'@'localhost'");
            throw;
        }
    }
}
