using System.Net.Mail;
using static SportProkat.Data.Database;

namespace SportProkat.Views;

public class SettingsScreen : UiScreen
{
    public SettingsScreen(AppContainer app, Action back) : base(app)
    {
        Body.Visible = false;
        var tabs = new TabControl { Dock = DockStyle.Fill };
        Controls.Add(tabs);
        tabs.BringToFront();
        Progress.BringToFront();
        tabs.BringToFront();
        FlowLayoutPanel Tab(string title)
        {
            var tab = new TabPage(title);
            var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new Padding(15) };
            tab.Controls.Add(panel);
            tabs.TabPages.Add(tab);
            return panel;
        }
        var profile = Tab("Профиль");
        var settings = Tab("Настройки");
        var feedback = Tab("Обратная связь");
        if (app.User.UserId != 0)
        {
            var login = Field("Логин", new TextBox { ReadOnly = true, Text = app.User.Login }, profile);
            var role = Field("Роль", new TextBox { ReadOnly = true, Text = app.User.Role }, profile);
            var name = Field("ФИО", new TextBox { ReadOnly = true }, profile);
            var phone = Field("Телефон", new MaskedTextBox("+7 (000) 000-00-00"), profile);
            var email = Field("Электронная почта", new TextBox { MaxLength = 254, PlaceholderText = "name@example.ru" }, profile);
            Button("Сохранить профиль", async () => await RunAsync(async () =>
            {
                if (!phone.MaskCompleted)
                    throw new Exception("Введите полный номер телефона.");
                string address = email.Text.Trim();
                if (!MailAddress.TryCreate(address, out var mail) || mail.Address != address || !mail.Host.Contains('.'))
                    throw new Exception("Проверьте электронную почту.");
                string telephone = phone.Text;
                await Task.Run(() => app.Store.SaveProfile(telephone, address));
            }), profile);
            email.TextChanged += (_, _) => Errors.SetError(email, MailAddress.TryCreate(email.Text.Trim(), out _) ? "" : "Проверьте электронную почту");
            Load += async (_, _) => await RunAsync(async () =>
            {
                var data = await Task.Run(() => app.Store.Profile());
                if (data.Rows.Count == 0)
                    throw new Exception("Профиль недоступен.");
                var row = data.Rows[0];
                name.Text = $"{row["last_name"]} {row["first_name"]} {row["patronymic"]}";
                string digits = new string(row["phone"].ToString()!.Where(char.IsDigit).ToArray());
                phone.Text = digits.Length == 11 ? digits[1..] : digits;
                email.Text = row["email"].ToString();
            });
        }
        else
            profile.Controls.Add(new Label { Text = "Профиль доступен после входа.", Width = 700, Height = 40 });
        bool connectionEditable = app.User.UserId == 0;
        var server = Field("Сервер MySQL", new TextBox { Text = app.Settings.Server, Enabled = connectionEditable }, settings);
        var port = Field("Порт", new NumericUpDown { Minimum = 1, Maximum = 65535, Value = app.Settings.Port, Enabled = connectionEditable }, settings);
        var database = Field("База данных", new TextBox { Text = app.Settings.Database, Enabled = connectionEditable }, settings);
        var addressField = Field("Адрес пункта проката", new TextBox { Text = app.Settings.PickupAddress, ReadOnly = !app.User.IsAdmin, MaxLength = 255 }, settings);
        var remember = Field("Запоминание входа", new CheckBox { Text = "Запомнить только логин", Checked = app.Settings.RememberLogin }, settings);
        Button("Сохранить настройки", () => Run(() =>
        {
            if (string.IsNullOrWhiteSpace(server.Text) || string.IsNullOrWhiteSpace(database.Text))
                throw new Exception("Укажите сервер и существующую БД.");
            app.Settings.Server = server.Text.Trim();
            app.Settings.Port = (uint)port.Value;
            app.Settings.Database = database.Text.Trim();
            if (app.User.IsAdmin)
                app.Settings.PickupAddress = addressField.Text.Trim();
            app.Settings.RememberLogin = remember.Checked;
            if (!remember.Checked)
                app.Settings.LastLogin = "";
            app.Settings.Save();
            Result.Text = "Настройки сохранены";
        }), settings);
        var message = Field("Замечания", new TextBox { Text = app.Settings.Feedback, Multiline = true, Height = 110, MaxLength = 4000 }, feedback);
        if (message.Parent is FlowLayoutPanel panel)
            panel.Height = 125;
        Button("Сохранить замечание", () => Run(() =>
        {
            app.Settings.Feedback = message.Text;
            app.Settings.Save();
            Result.Text = "Замечание сохранено на этом компьютере";
        }), feedback);
        Button("Выгрузить замечание", () => Run(() =>
        {
            using var dialog = new SaveFileDialog { Filter = "Текст (*.txt)|*.txt", FileName = "Замечания.txt" };
            if (dialog.ShowDialog(this) == DialogResult.OK)
                File.WriteAllText(dialog.FileName, message.Text);
        }), feedback);
        feedback.Controls.Add(new Label { Text = "Замечание можно сохранить и передать преподавателю. Отправки через интернет нет.", Width = 760, Height = 60 });
        Button("Назад", back, settings);
    }

    private void InitializeComponent()
    {

    }
}
