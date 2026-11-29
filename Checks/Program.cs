using System.Security.Cryptography;
using System.Text;
using SportProkat.Services;
using SportProkat.Models;

int passed=0;
void Check(string name,Action test)
{
    test();passed++;Console.WriteLine("OK: "+name);
}
void Assert(bool value) { if(!value)throw new Exception("Проверка не пройдена"); }
void Reject(Action action)
{
    bool rejected=false;
    try{action();}catch(Exception){rejected=true;}
    Assert(rejected);
}
Check("Совместимость SHA-256 с MySQL (password + salt)",()=>
{
    string salt="A1";
    string expected=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("Пароль!2026"+salt)));
    Assert(Passwords.HashPassword("Пароль!2026",salt)==expected);
    Assert(Passwords.Verify("Пароль!2026",salt,expected.ToLowerInvariant()));
});
Check("Неверный пароль отклоняется",()=>
{
    string salt=Passwords.GetSalt();Assert(!Passwords.Verify("wrong",salt,Passwords.HashPassword("correct",salt)));
});
Check("Соли имеют длину 64 и отличаются",()=>
{
    var a=Passwords.GetSalt();var b=Passwords.GetSalt();Assert(a.Length==64&&b.Length==64&&a!=b&&a.All(Uri.IsHexDigit));
});
Check("Корректная регистрация, разные длины адресов почты",()=>
{
    foreach(string email in new[]{"a@b.ru","first.last+study@example.com"})AuthService.Validate("Коптева","Алина","+7 (900) 123-45-67",email,"client_01","Sport!2026");
});
Check("Некорректные обязательные поля отклоняются",()=>
{
    Reject(()=>AuthService.Validate("","Алина","+7 (900) 123-45-67","a@b.ru","client_01","Sport!2026"));
    Reject(()=>AuthService.Validate("Коптева","Алина","+7 (90_) ___-__-__","a@b.ru","client_01","Sport!2026"));
    Reject(()=>AuthService.Validate("Коптева","Алина","+7 (900) 123-45-67","abc","client_01","Sport!2026"));
    Reject(()=>AuthService.Validate("Коптева","Алина","+7 (900) 123-45-67","a@b.ru","x'; DROP USER root;","Sport!2026"));
    Reject(()=>AuthService.Validate("Коптева","Алина","+7 (900) 123-45-67","a@b.ru","client_01","123"));
});
Check("Роли не дают клиенту или мастеру права сотрудника",()=>
{
    var s=new UserSession { UserId=1,Role="Клиент" };Assert(s.IsClient&&!s.IsStaff&&!s.IsMaster&&!s.IsAdmin);
    s.Role="Мастер по ремонту";Assert(s.IsMaster&&!s.IsStaff&&!s.IsClient);
    s.Role="Администратор";Assert(s.IsAdmin&&s.IsStaff&&s.IsMaster);
    s.Clear();Assert(s.UserId==0&&s.Role==""&&s.Login=="");
});
Check("Шифрование и расшифрование почты", () =>
{
    foreach (string original in new[] { "a@b.ru", "anna.test@example.ru", "пользователь@пример.рф", "" })
    {
        string encrypted = SimpleCipher.Encrypt(original);
        Assert(SimpleCipher.Decrypt(encrypted) == original);
        if (original.Length > 0) Assert(encrypted != original && encrypted.StartsWith("SPC1:"));
    }
});
Check("Старые записи и повреждённый шифротекст", () =>
{
    Assert(SimpleCipher.Decrypt("old@example.ru") == "old@example.ru");
    Reject(() => SimpleCipher.Decrypt("SPC1:!"));
});
Check("Расшифровка почты в таблице", () =>
{
    var table = new System.Data.DataTable();
    table.Columns.Add("email", typeof(string));
    table.Rows.Add(SimpleCipher.Encrypt("anna@example.ru"));
    table.Rows.Add("old@example.ru");
    table.Rows.Add(DBNull.Value);
    SimpleCipher.DecryptEmails(table);
    Assert((string)table.Rows[0]["email"] == "anna@example.ru");
    Assert((string)table.Rows[1]["email"] == "old@example.ru");
    Assert(table.Rows[2].IsNull("email"));
});
Console.WriteLine($"Проверок пройдено: {passed}");
