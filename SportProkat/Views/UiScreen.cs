using System.Data;
using MySql.Data.MySqlClient;

namespace SportProkat.Views;

public class UiScreen : UserControl
{
    protected const string DateTimeFormat = "dd.MM.yyyy HH:mm";
    protected readonly AppContainer App = null!;
    protected readonly ToolTip Tips = new();
    protected readonly ErrorProvider Errors = new();
    protected readonly ProgressBar Progress = new() { Dock = DockStyle.Top, Height = 5, Visible = false, Style = ProgressBarStyle.Marquee };
    protected readonly Label Result = new() { Dock = DockStyle.Bottom, Height = 30, ForeColor = Color.FromArgb(40, 80, 110), Padding = new Padding(5) };
    protected readonly FlowLayoutPanel Body = new() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new Padding(15) };
    public UiScreen()
    {
        Dock = DockStyle.Fill;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10);
        Errors.ContainerControl = this;
        Controls.Add(Body);
        Controls.Add(Result);
        Controls.Add(Progress);
    }

    public UiScreen(AppContainer app) : this()
    {
        App = app;
    }

    protected T Field<T>(string label, T field, Control? parent = null) where T : Control
    {
        parent ??= Body;
        var panel = new FlowLayoutPanel { Width = 760, Height = 45, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
        panel.Controls.Add(new Label { Text = label, Width = 200, Height = 30, TextAlign = ContentAlignment.MiddleLeft });
        if (field.Width < 250)
            field.Width = 320;
        panel.Controls.Add(field);
        parent.Controls.Add(panel);
        Tips.SetToolTip(field, label);
        return field;
    }
    protected Button Button(string text, Action action, Control? parent = null)
    {
        var button = new Button { Text = text, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, MinimumSize = new Size(140, 34), Padding = new Padding(8, 2, 8, 2), FlatStyle = FlatStyle.Flat, Margin = new Padding(3, 5, 3, 5) };
        button.Click += (_, _) => action();
        (parent ?? Body).Controls.Add(button);
        Tips.SetToolTip(button, text);
        return button;
    }
    protected static FlowLayoutPanel Toolbar() => new() { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, AutoScroll = false, WrapContents = true, Padding = new Padding(4) };
    protected void ShowTable(DataGridView grid, params Control[] headers)
    {
        SuspendLayout();
        Body.Hide();
        Controls.Add(grid);
        foreach (Control header in headers)
            Controls.Add(header);
        // WinForms docks from back to front. Reserve room for the bars before filling the grid.
        grid.BringToFront();
        foreach (Control header in headers.Reverse())
            header.SendToBack();
        Progress.SendToBack();
        Result.SendToBack();

        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.BackgroundColor = Color.White;
        grid.RowHeadersVisible = false;
        grid.BorderStyle = BorderStyle.FixedSingle;
        grid.ScrollBars = ScrollBars.Both;
        ResumeLayout();
    }
    protected static DataRow Row(DataGridView grid) => (grid.CurrentRow?.DataBoundItem as DataRowView)?.Row ?? throw new Exception("Выберите запись в таблице.");
    protected bool Required(Control field, string value)
    {
        bool valid = !string.IsNullOrWhiteSpace(value);
        Errors.SetError(field, valid ? "" : "Обязательное поле");
        return valid;
    }
    protected void Run(Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex) { ShowError(ex); }
    }
    protected async Task RunAsync(Func<Task> action)
    {
        if (!Enabled)
            return;
        Enabled = false;
        UseWaitCursor = true;
        Progress.Visible = true;
        Result.Text = "Загрузка…";
        try
        {
            await action();
            if (!IsDisposed)
                Result.Text = "Готово";
        }
        catch (Exception ex) { if (!IsDisposed) ShowError(ex); }
        finally { if (!IsDisposed) { Enabled = true; UseWaitCursor = false; Progress.Visible = false; } }
    }
    private void ShowError(Exception ex)
    {
        string message = ex is MySqlException mysql ? mysql.Number switch
        {
            1062 => "Запись с таким логином, номером или ключом уже существует.",
            1045 => "MySQL не принял логин или пароль. Проверьте подключение и активацию учётной записи.",
            1049 => "База SportProkat не найдена. Укажите существующую БД в настройках.",
            1142 or 1143 => "Недостаточно прав для этой операции.",
            1146 or 1054 => "Структура БД не соответствует приложению. Проверьте выбранную базу и версию дампа.",
            1451 => "Запись связана с арендой или ремонтом. Удаление невозможно.",
            _ => mysql.Message
        } : ex.Message;
        Result.Text = message;
        MessageBox.Show(this, message, "СпортПрокат", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
    protected static bool Confirm(string text) => MessageBox.Show(text, "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Tips.Dispose();
            Errors.Dispose();
        }
        base.Dispose(disposing);
    }
    private static readonly HashSet<string> InternalColumns = new(StringComparer.OrdinalIgnoreCase)
    {
        "equipment_id", "category_id", "rental_id", "user_id", "processed_by",
        "payment_id", "request_key", "contract_id", "rental_contract_id",
        "receipt_id", "repair_id", "log_id"
    };

    private static readonly Dictionary<string, int> WrappedColumnWidths = new()
    {
        ["client_name"] = 230,
        ["staff_name"] = 215,
        ["master_name"] = 215,
        ["rental_equipment"] = 205,
        ["equipment_name"] = 245,
        ["defect_description"] = 250,
        ["damage_description"] = 250,
        ["return_condition"] = 175,
        ["diagnosis"] = 245,
        ["result"] = 245
    };

    public static void Headers(DataGridView grid)
    {
        var names = new Dictionary<string, string>
        {
            ["inventory_number"] = "Инвентарный номер",
            ["equipment_name"] = "Наименование",
            ["rental_equipment"] = "Спортинвентарь",
            ["category_name"] = "Категория",
            ["technical_condition"] = "Состояние",
            ["hourly_rate"] = "Тариф, руб./час",
            ["client_name"] = "ФИО клиента",
            ["rental_start"] = "Начало аренды",
            ["rental_end"] = "Окончание аренды",
            ["rental_number"] = "Номер аренды",
            ["total_amount"] = "Стоимость аренды, руб.",
            ["status"] = "Статус",
            ["issued_at"] = "Дата выдачи",
            ["returned_at"] = "Дата возврата",
            ["staff_name"] = "ФИО сотрудника",
            ["master_name"] = "ФИО мастера",
            ["return_condition"] = "Состояние при возврате",
            ["damage_description"] = "Описание повреждения",
            ["payment_type"] = "Тип платежа",
            ["payment_number"] = "Номер платежа",
            ["amount"] = "Сумма платежа, руб.",
            ["paid_at"] = "Дата платежа",
            ["processed_at"] = "Дата обработки",
            ["contract_number"] = "Номер договора",
            ["created_at"] = "Дата создания",
            ["signed_at"] = "Дата подписания",
            ["receipt_number"] = "Номер чека",
            ["receipt_issued_at"] = "Дата формирования чека",
            ["repair_number"] = "Номер заявки",
            ["defect_description"] = "Неисправность",
            ["reported_at"] = "Дата заявки",
            ["completed_at"] = "Завершение ремонта",
            ["diagnosis"] = "Диагностика",
            ["result"] = "Результат",
            ["started_at"] = "Начало ремонта",
            ["checked_at"] = "Дата проверки",
            ["login"] = "Логин",
            ["last_name"] = "Фамилия",
            ["first_name"] = "Имя",
            ["patronymic"] = "Отчество",
            ["phone"] = "Телефон",
            ["email"] = "Почта",
            ["role"] = "Роль",
            ["is_active"] = "Активен",
            ["logged_at"] = "Дата и время",
            ["event_type"] = "Событие"
        };
        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        foreach (DataGridViewColumn col in grid.Columns)
        {
            if (InternalColumns.Contains(col.Name))
            {
                col.Visible = false;
                continue;
            }
            if (names.TryGetValue(col.Name, out string? name))
                col.HeaderText = name;
            col.DefaultCellStyle.NullValue = "—";
            if (col.ValueType == typeof(decimal))
                col.DefaultCellStyle.Format = "N2";
            if (col.ValueType == typeof(DateTime))
                col.DefaultCellStyle.Format = DateTimeFormat;
            if (WrappedColumnWidths.TryGetValue(col.Name, out int width))
            {
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                col.Width = width;
                col.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }
            else
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        }
        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
    }
}
