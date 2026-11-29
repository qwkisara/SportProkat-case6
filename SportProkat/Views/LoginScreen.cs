namespace SportProkat.Views;

public class LoginScreen : UiScreen
{
    public LoginScreen(AppContainer app, Action entered, Action register, Action settings) : base(app)
    {
        Body.Controls.Add(new Label { Text = "Вход в СпортПрокат", Font = new Font("Segoe UI", 20), Width = 600, Height = 70 });
        var login = Field("Логин", new TextBox { Text = app.Settings.RememberLogin ? app.Settings.LastLogin : "", MaxLength = 32 });
        var password = Field("Пароль", new TextBox { UseSystemPasswordChar = true, MaxLength = 128 });
        var show = new CheckBox { Text = "Показать пароль", AutoSize = true };
        show.CheckedChanged += (_, _) => password.UseSystemPasswordChar = !show.Checked;
        Body.Controls.Add(show);
        Tips.SetToolTip(show, "Показать или скрыть введённый пароль");
        var remember = new CheckBox { Text = "Запомнить логин", Checked = app.Settings.RememberLogin, AutoSize = true };
        Body.Controls.Add(remember);
        Tips.SetToolTip(remember, "Пароль пользователя не сохраняется");
        var actions = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(520, 0),
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Margin = new Padding(3, 10, 3, 0)
        };
        Body.Controls.Add(actions);
        var enter = Button("Войти", async () => await RunAsync(async () =>
        {
            string name = login.Text.Trim(), secret = password.Text;
            await Task.Run(() => app.Auth.Login(name, secret));
            app.Settings.RememberLogin = remember.Checked;
            app.Settings.LastLogin = remember.Checked ? name : "";
            app.Settings.Save();
            password.Clear();
            entered();
        }), actions);
        void ValidateFields()
        {
            bool a = Required(login, login.Text), b = Required(password, password.Text);
            enter.Enabled = a && b;
        }
        login.TextChanged += (_, _) => ValidateFields();
        password.TextChanged += (_, _) => ValidateFields();
        enter.Enabled = false;
        password.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter && enter.Enabled) { e.SuppressKeyPress = true; enter.PerformClick(); } };
        Button("Регистрация", register, actions);
        Button("Настройки подключения", settings, actions);
    }

    private void InitializeComponent()
    {

    }
}
