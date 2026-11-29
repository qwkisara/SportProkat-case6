using System.Net.Mail;
namespace SportProkat.Views;

public class RegisterScreen : UiScreen
{
    public RegisterScreen(AppContainer app, Action back, bool staff = false) : base(app)
    {
        Body.Controls.Add(new Label { Text = staff ? "Новая учётная запись" : "Регистрация клиента", Width = 700, Height = 45, Font = new Font("Segoe UI", 18) });
        var last = Field("Фамилия", new TextBox { MaxLength = 60 });
        var first = Field("Имя", new TextBox { MaxLength = 60 });
        var pat = Field("Отчество (необязательно)", new TextBox { MaxLength = 60 });
        var phone = Field("Телефон", new MaskedTextBox("+7 (000) 000-00-00"));
        var email = Field("Электронная почта", new TextBox { MaxLength = 254, PlaceholderText = "name@example.ru" });
        var login = Field("Логин", new TextBox { MaxLength = 32 });
        var password = Field("Пароль", new TextBox { UseSystemPasswordChar = true, MaxLength = 128 });
        var repeat = Field("Повтор пароля", new TextBox { UseSystemPasswordChar = true, MaxLength = 128 });
        ComboBox? role = null;
        if (staff)
        {
            role = Field("Роль", new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList });
            role.Items.AddRange(new object[] { "Клиент", "Сотрудник пункта проката", "Мастер по ремонту", "Администратор" });
            role.SelectedIndex = 1;
        }
        var save = Button("Зарегистрировать", async () => await RunAsync(async () =>
        {
            string a = last.Text.Trim(), b = first.Text.Trim(), c = pat.Text.Trim(), d = phone.Text, e = email.Text.Trim(), f = login.Text.Trim(), g = password.Text;
            string selectedRole = role?.Text ?? "Клиент";
            await Task.Run(() =>
            {
                if (staff)
                    app.Accounts.Add(a, b, c, d, e, f, g, selectedRole);
                else
                    app.Auth.Register(a, b, c, d, e, f, g);
            });
            MessageBox.Show(this, "Запись создана. Администратор должен активировать доступ и назначить пароль входа.");
            password.Clear();
            repeat.Clear();
            back();
        }));
        save.Enabled = false;
        void ValidateFields()
        {
            bool valid = true;
            foreach (var f in new[] { last, first, login, password, repeat })
                if (!Required(f, f.Text))
                    valid = false;
            bool goodPhone = phone.MaskCompleted;
            Errors.SetError(phone, goodPhone ? "" : "Введите полный телефон");
            valid &= goodPhone;
            bool goodEmail = MailAddress.TryCreate(email.Text.Trim(), out var address) && address.Address == email.Text.Trim() && address.Host.Contains('.');
            Errors.SetError(email, goodEmail ? "" : "Пример: name@example.ru");
            valid &= goodEmail;
            bool same = password.Text == repeat.Text;
            Errors.SetError(repeat, same ? "" : "Пароли не совпадают");
            bool goodLogin = System.Text.RegularExpressions.Regex.IsMatch(login.Text, "^[A-Za-z0-9_]{3,32}$");
            Errors.SetError(login, goodLogin ? "" : "3–32 латинские буквы, цифры или _");
            Errors.SetError(password, password.Text.Length >= 6 ? "" : "Не менее 6 символов");
            save.Enabled = valid && same && password.Text.Length >= 6 && goodLogin;
        }
        foreach (var f in new Control[] { last, first, phone, email, login, password, repeat })
            f.TextChanged += (_, _) => ValidateFields();
        Tips.SetToolTip(email, "Адрес почты проверяется целиком; длина имени и домена может отличаться");
        Tips.SetToolTip(login, "Латинские буквы, цифры, _: от 3 до 32 символов");
        Button("Назад", back);
    }

    private void InitializeComponent()
    {

    }
}
