using SportProkat.Views;

namespace SportProkat;

public partial class Form1 : Form
{
    private readonly AppContainer app;
    private readonly Panel host = new() { Dock = DockStyle.Fill, Padding = new Padding(5) };
    private readonly FlowLayoutPanel navigation = new() { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Padding = new Padding(8), BackColor = Color.FromArgb(225, 238, 245) };
    private readonly ToolStripStatusLabel userLabel = new();
    private readonly ToolStripStatusLabel clockLabel = new() { Spring = true, TextAlign = ContentAlignment.MiddleRight };
    private readonly System.Windows.Forms.Timer clock = new() { Interval = 1000 };
    private readonly DateTime openedAt = DateTime.Now;
    public Form1() : this(Program.Container) { }
    public Form1(AppContainer container)
    {
        app = container;
        InitializeComponent();
        Text = "СпортПрокат";
        MinimumSize = new Size(980, 650);
        Font = new Font("Segoe UI", 10);
        Size = new Size(Math.Max(980, app.Settings.WindowWidth), Math.Max(650, app.Settings.WindowHeight));
        if (app.Settings.WindowLeft >= 0 && Screen.AllScreens.Any(s => s.WorkingArea.IntersectsWith(new Rectangle(app.Settings.WindowLeft, app.Settings.WindowTop, Width, Height))))
        {
            StartPosition = FormStartPosition.Manual;
            Location = new Point(app.Settings.WindowLeft, app.Settings.WindowTop);
        }
        if (app.Settings.Maximized)
            WindowState = FormWindowState.Maximized;
        var status = new StatusStrip();
        status.Items.Add(userLabel);
        status.Items.Add(clockLabel);
        Controls.Add(host);
        Controls.Add(navigation);
        Controls.Add(status);
        clock.Tick += (_, _) => clockLabel.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss") + "   Работа: " + (DateTime.Now - openedAt).ToString(@"hh\:mm\:ss");
        clock.Start();
        FormClosing += OnClosing;
        ShowLogin();
    }
    private void ShowScreen(UserControl screen)
    {
        foreach (Control old in host.Controls.Cast<Control>().ToArray())
        {
            host.Controls.Remove(old);
            old.Dispose();
        }
        host.Controls.Add(screen);
        screen.Dock = DockStyle.Fill;
    }
    private void ShowLogin()
    {
        navigation.Controls.Clear();
        navigation.Visible = false;
        userLabel.Text = "Вход не выполнен";
        ShowScreen(new LoginScreen(app, ShowHome, () => ShowScreen(new RegisterScreen(app, ShowLogin)), () => ShowScreen(new SettingsScreen(app, ShowLogin))));
    }
    private void Nav(string text, Action action)
    {
        var button = new Button { Text = text, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, MinimumSize = new Size(0, 34), Padding = new Padding(6, 2, 6, 2), FlatStyle = FlatStyle.Flat };
        button.Click += (_, _) =>
        {
            if (host.Controls.Count > 0 && !host.Controls[0].Enabled)
                return;
            try
            {
                app.Db.CheckSession();
                action();
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "СпортПрокат"); }
        };
        navigation.Controls.Add(button);
    }
    private void ShowHome()
    {
        navigation.Visible = true;
        navigation.Controls.Clear();
        userLabel.Text = app.User.Login + " | " + app.User.Role;
        Nav("Каталог", () => ShowScreen(new CatalogScreen(app, ShowBooking)));
        if (app.User.IsClient || app.User.IsStaff)
        {
            Nav(app.User.IsClient ? "Мои аренды" : "Аренды", () => Records("Аренды"));
            Nav("Платежи", () => Records("Платежи"));
            Nav("Договоры", () => Records("Договоры"));
            Nav("Чеки", () => Records("Чеки"));
        }
        if (app.User.IsStaff || app.User.IsMaster)
            Nav("Ремонты", () => Records("Ремонты"));
        if (app.User.IsAdmin)
        {
            Nav("Журнал и статистика", () => ShowScreen(new AdminScreen(app)));
            Nav("Пользователи", Users);
        }
        Nav("Настройки", () => ShowScreen(new SettingsScreen(app, () => ShowScreen(new CatalogScreen(app, ShowBooking)))));
        Nav("Заметки", () => { using var notes = new RentalNotesForm(); notes.ShowDialog(this); });
        // Выход остаётся доступен и после блокировки пользователя.
        var logout = new Button { Text = "Выход", AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, MinimumSize = new Size(0, 34), Padding = new Padding(6, 2, 6, 2) };
        logout.Click += (_, _) =>
        {
            if (host.Controls.Count > 0 && !host.Controls[0].Enabled)
                return;
            try
            {
                app.Auth.Logout();
            }
            catch (Exception ex) { MessageBox.Show(this, "Не удалось записать выход: " + ex.Message); }
            ShowLogin();
        };
        navigation.Controls.Add(logout);
        ShowScreen(new CatalogScreen(app, ShowBooking));
    }
    private void Records(string kind) => ShowScreen(new RecordsScreen(app, kind, () => ShowBooking(0)));
    private void ShowBooking(int equipment) => ShowScreen(new BookingScreen(app, equipment, () => Records("Аренды")));
    private void Users() => ShowScreen(new UsersScreen(app, () => ShowScreen(new RegisterScreen(app, Users, true))));
    private void OnClosing(object? sender, FormClosingEventArgs e)
    {
        if (host.Controls.Count > 0 && !host.Controls[0].Enabled)
        {
            e.Cancel = true;
            return;
        }
        var bounds = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
        app.Settings.WindowWidth = bounds.Width;
        app.Settings.WindowHeight = bounds.Height;
        app.Settings.WindowLeft = bounds.Left;
        app.Settings.WindowTop = bounds.Top;
        app.Settings.Maximized = WindowState == FormWindowState.Maximized;
        try
        {
            app.Settings.Save();
        }
        catch (Exception ex) { MessageBox.Show(this, "Настройки не сохранены: " + ex.Message); }
        try
        {
            app.Auth.Logout();
        }
        catch { /* Закрытие приложения не отменяется при недоступной БД. */ }
        clock.Stop();
        clock.Dispose();
    }
}
