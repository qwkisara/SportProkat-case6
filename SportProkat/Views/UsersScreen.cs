using static SportProkat.Data.Database;
namespace SportProkat.Views;

public class UsersScreen : UiScreen
{
    private readonly DataGridView grid = new();
    public UsersScreen(AppContainer app, Action add) : base(app)
    {
        if (!app.User.IsAdmin)
            throw new Exception("Доступ только администратору.");
        var tools = Toolbar();
        ShowTable(grid, tools);
        Button("Обновить", async () => await LoadData(), tools);
        Button("Добавить", add, tools);
        Button("Изменить роль", () => Run(ChangeRole), tools);
        Button("Активировать", () => Run(() => Manage(true)), tools);
        Button("Заблокировать", () => Run(() => Manage(false)), tools);
        Button("Разблокировать", () => Run(() => Manage(null)), tools);
        Load += async (_, _) => await LoadData();
    }
    private async Task LoadData() => await RunAsync(async () =>
    {
        grid.DataSource = await Task.Run(() => App.Store.Users());
        Headers(grid);
    });
    private void Manage(bool? activate)
    {
        var row = Row(grid);
        int id = Convert.ToInt32(row["user_id"]);
        string login = row["login"].ToString()!;
        using var dialog = new EntryDialog("Управление доступом: " + login);
        dialog.Add("Служебное подключение", new Label { Text = "Нужен аккаунт MySQL с CREATE USER и правом назначения ролей. Реквизиты не сохраняются.", Height = 55 });
        var operatorLogin = dialog.Add("Служебный логин", new TextBox());
        var operatorPassword = dialog.Add("Служебный пароль", new TextBox { UseSystemPasswordChar = true });
        TextBox? newPassword = null;
        if (activate == true)
            newPassword = dialog.Add("Новый пароль пользователя", new TextBox { UseSystemPasswordChar = true, MaxLength = 128 });
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;
        if (!Confirm("Изменить доступ пользователя «" + login + "»?"))
            return;
        if (activate == true)
            App.Accounts.Activate(id, newPassword!.Text, operatorLogin.Text.Trim(), operatorPassword.Text);
        else
            App.Accounts.SetBlocked(id, activate == false, operatorLogin.Text.Trim(), operatorPassword.Text);
        operatorPassword.Clear();
        newPassword?.Clear();
        _ = LoadData();
    }

    private void InitializeComponent()
    {

    }

    private void ChangeRole()
    {
        var row = Row(grid);
        using var dialog = new EntryDialog("Смена роли: " + row["login"]);
        var role = dialog.Add("Роль", new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList });
        role.Items.AddRange(new object[] { "Клиент", "Сотрудник пункта проката", "Мастер по ремонту", "Администратор" });
        role.SelectedItem = row["role"].ToString();
        var login = dialog.Add("Служебный логин MySQL", new TextBox());
        var password = dialog.Add("Служебный пароль MySQL", new TextBox { UseSystemPasswordChar = true });
        if (dialog.ShowDialog(this) != DialogResult.OK || !Confirm("Изменить роль пользователя?"))
            return;
        App.Accounts.ChangeRole(Convert.ToInt32(row["user_id"]), role.Text, login.Text.Trim(), password.Text);
        password.Clear();
        _ = LoadData();
    }
}
