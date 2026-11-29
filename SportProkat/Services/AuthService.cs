using System.Text.RegularExpressions;
using System.Net.Mail;
using SportProkat.Data;
using SportProkat.Models;
using static SportProkat.Data.Database;

namespace SportProkat.Services;

public class AuthService
{
    private readonly Database db;
    private readonly AppSettings settings;
    private readonly UserSession session;

    public AuthService(Database db, AppSettings settings, UserSession session)
    {
        this.db = db;
        this.settings = settings;
        this.session = session;
    }

    public void Login(string login, string password)
    {
        session.Clear();
        var table = ReadWith(db.ConnectionString(settings.ReaderLogin, settings.ReaderPassword),
            "SELECT user_id,pwd_hash,salt,role,is_active FROM users WHERE login=@login", P("@login", login));
        if (table.Rows.Count != 1)
            throw new Exception("Неверный логин или пароль.");
        var row = table.Rows[0];
        if (!Convert.ToBoolean(row["is_active"]) || row.IsNull("salt") || row.IsNull("pwd_hash") ||
            !Passwords.Verify(password, row["salt"].ToString()!, row["pwd_hash"].ToString()!))
            throw new Exception("Неверный пароль или учётная запись не активирована.");
        string role = row["role"].ToString()!;
        if (!new[] { "Клиент", "Сотрудник пункта проката", "Мастер по ремонту", "Администратор" }.Contains(role))
            throw new Exception("Неизвестная роль.");
        string connection = db.ConnectionString(login, password);
        ExecuteWith(connection, "INSERT INTO audit_log (event_type) VALUES ('Вход')");
        session.ConnectionString = connection;
        session.UserId = Convert.ToInt32(row["user_id"]);
        session.Login = login;
        session.Role = role;
    }

    public void Logout()
    {
        try
        {
            if (session.UserId != 0)
                db.Execute("INSERT INTO audit_log (event_type) VALUES ('Выход')");
        }
        finally { session.Clear(); }
    }

    public static void Validate(string lastName, string firstName, string phone, string email, string login, string password)
    {
        if (string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(firstName))
            throw new Exception("Введите фамилию и имя.");
        if (lastName.Length > 60 || firstName.Length > 60)
            throw new Exception("Имя и фамилия: не более 60 символов.");
        if (phone.Count(char.IsDigit) != 11)
            throw new Exception("Введите полный номер телефона.");
        if (!MailAddress.TryCreate(email, out var address) || address.Address != email || !address.Host.Contains('.'))
            throw new Exception("Проверьте адрес электронной почты.");
        if (!Regex.IsMatch(login, "^[A-Za-z0-9_]{3,32}$"))
            throw new Exception("Логин: 3–32 латинские буквы, цифры или знак _. ");
        if (password.Length < 6 || password.Length > 128)
            throw new Exception("Пароль: от 6 до 128 символов.");
    }

    public void Register(string lastName, string firstName, string patronymic, string phone, string email, string login, string password)
    {
        Validate(lastName, firstName, phone, email, login, password);
        string salt = Passwords.GetSalt();
        ExecuteWith(db.ConnectionString(settings.RegisterLogin, settings.RegisterPassword),
            "INSERT INTO users (last_name,first_name,patronymic,phone,email,login,pwd_hash,salt) VALUES (@last,@first,@pat,@phone,@email,@login,@hash,@salt)",
            P("@last", lastName), P("@first", firstName), P("@pat", patronymic), P("@phone", phone), P("@email", SimpleCipher.Encrypt(email)),
            P("@login", login), P("@hash", Passwords.HashPassword(password, salt)), P("@salt", salt));
    }
}
