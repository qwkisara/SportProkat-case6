namespace SportProkat.Models;

public class UserSession
{
    public int UserId
    {
        get; set;
    }
    public string Login { get; set; } = "";
    public string Role { get; set; } = "";
    internal string ConnectionString { get; set; } = "";
    public bool IsAdmin => Role == "Администратор";
    public bool IsStaff => IsAdmin || Role == "Сотрудник пункта проката";
    public bool IsMaster => IsAdmin || Role == "Мастер по ремонту";
    public bool IsClient => Role == "Клиент";
    public void Clear()
    {
        UserId = 0;
        Login = "";
        Role = "";
        ConnectionString = "";
    }
}
