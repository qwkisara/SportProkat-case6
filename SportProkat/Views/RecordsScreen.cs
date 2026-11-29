using System.Data;
using System.Text;
using SportProkat.Services;
using static SportProkat.Data.Database;

namespace SportProkat.Views;

public class RecordsScreen : UiScreen
{
    private readonly string kind;
    private readonly DataGridView grid = new();
    private readonly TextBox search = new() { Width = 220, PlaceholderText = "Поиск по списку" };
    private readonly FlowLayoutPanel tools = Toolbar();
    private DataTable table = new();
    private readonly Dictionary<string, string> paymentKeys = new();
    public RecordsScreen(AppContainer app, string section, Action book) : base(app)
    {
        kind = section;
        ShowTable(grid, tools);
        tools.Controls.Add(search);
        Tips.SetToolTip(search, "Поиск по содержимому всех столбцов списка");
        search.TextChanged += (_, _) => Filter();
        Button("Обновить", async () => await LoadData(), tools);
        if (kind == "Аренды")
        {
            Button("Новая аренда", book, tools);
            Button("Отменить", () => Run(() =>
            {
                int id = SelectedId("rental_id");
                if (!Confirm($"Отменить аренду № {id}?"))
                    return;
                app.Rentals.CancelRental(id);
                _ = LoadData();
            }), tools);
            if (app.User.IsStaff)
            {
                Button("Оформить договор", () => Run(() => { app.Rentals.CreateContract(SelectedId("rental_id")); _ = LoadData(); }), tools);
                Button("Выдать", () => Run(() => { int id = SelectedId("rental_id"); if (Confirm($"Выдать инвентарь по аренде № {id}?")) { app.Rentals.IssueRental(id); _ = LoadData(); } }), tools);
                Button("Принять возврат", () => Run(ReturnRental), tools);
            }
        }
        if (kind == "Платежи")
        {
            Button("Новый платёж", () => Run(NewPayment), tools);
            if (app.User.IsStaff)
            {
                Button("Тест: оплачен", () => Run(() => ConfirmPayment(true)), tools);
                Button("Тест: отклонён", () => Run(() => ConfirmPayment(false)), tools);
            }
        }
        if (kind == "Договоры" && app.User.IsStaff)
            Button("Подписан", () => Run(() => { if (Confirm("Подтвердить, что договор подписан клиентом?")) { app.Rentals.SignContract(SelectedId("rental_id")); _ = LoadData(); } }), tools);
        if (kind is "Договоры" or "Чеки")
            Button("Просмотр и печать", () => Run(Print), tools);
        if (kind == "Ремонты")
        {
            if (app.User.IsStaff)
            {
                Button("Новая заявка", () => Run(NewRepair), tools);
                Button("Назначить мастера", () => Run(AssignMaster), tools);
            }
            if (app.User.IsMaster)
                Button("Этап ремонта", () => Run(RepairStep), tools);
        }
        Load += async (_, _) => await LoadData();
    }
    private int SelectedId(string field) => Convert.ToInt32(Row(grid)[field]);
    private async Task LoadData() => await RunAsync(async () =>
    {
        table = await Task.Run(() => App.Store.Records(kind));
        Filter();
    });
    private void Filter()
    {
        var filtered = table.Clone();
        string text = search.Text.Trim();
        foreach (DataRow row in table.Rows)
            if (row.ItemArray.Any(value =>
                (value?.ToString() ?? "").Contains(text, StringComparison.OrdinalIgnoreCase) ||
                value is DateTime date && date.ToString(DateTimeFormat).Contains(text, StringComparison.OrdinalIgnoreCase)))
                filtered.ImportRow(row);
        grid.DataSource = filtered;
        Headers(grid);
        Result.Text = $"Записей: {filtered.Rows.Count}";
    }
    private void NewPayment()
    {
        using var dialog = new EntryDialog("Запрос платежа");
        var rentals = App.Store.PayableRentals();
        var rental = dialog.Add("Аренда", new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = rentals, DisplayMember = "rental_label", ValueMember = "rental_id" });
        rental.DropDownWidth = Math.Min(Screen.FromControl(this).WorkingArea.Width, Math.Max(rental.Width,
            rentals.AsEnumerable().Select(row => TextRenderer.MeasureText(row.Field<string>("rental_label") ?? "", rental.Font).Width)
                .DefaultIfEmpty().Max() + SystemInformation.VerticalScrollBarWidth + 8));
        var type = dialog.Add("Вид платежа", new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList });
        type.Items.AddRange(new object[] { "Предоплата", "Доплата", "Полная оплата" });
        type.SelectedIndex = 0;
        dialog.Add("Обработка", new Label { Text = "Сумму рассчитает БД. Реального списания денег нет.", Height = 50 });
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;
        if (rental.SelectedValue is not int id)
            throw new Exception("Нет доступной аренды.");
        string lookup = id + ":" + type.Text;
        if (!paymentKeys.TryGetValue(lookup, out string? key))
        {
            key = Guid.NewGuid().ToString("N");
            paymentKeys[lookup] = key;
        }
        long payment = App.Rentals.RequestPayment(id, type.Text, key);
        MessageBox.Show(this, $"Платёж № {payment} ожидает обработки сотрудником. Реальная оплата не выполнялась.");
        _ = LoadData();
    }
    private void ConfirmPayment(bool success)
    {
        int id = SelectedId("payment_id");
        if (!Confirm($"Зафиксировать учебный результат платежа № {id}: " + (success ? "оплачен?" : "отклонён?")))
            return;
        App.Rentals.ConfirmTestPayment(id, success);
        _ = LoadData();
    }
    private void ReturnRental()
    {
        int id = SelectedId("rental_id");
        using var dialog = new EntryDialog("Возврат аренды № " + id);
        var damage = dialog.Add("Результат осмотра", new CheckBox { Text = "Есть повреждение", AutoSize = true });
        var description = dialog.Add("Описание повреждения", new TextBox { MaxLength = 255, Enabled = false });
        damage.CheckedChanged += (_, _) => description.Enabled = damage.Checked;
        if (dialog.ShowDialog(this) != DialogResult.OK || !Confirm("Завершить аренду после осмотра?"))
            return;
        App.Rentals.ReturnRental(id, damage.Checked, description.Text.Trim());
        _ = LoadData();
    }
    private void NewRepair()
    {
        using var dialog = new EntryDialog("Заявка на ремонт");
        var items = App.Store.RepairEquipment();
        var equipment = dialog.Add("Инвентарь", new ComboBox { DataSource = items, DisplayMember = "equipment_label", ValueMember = "equipment_id", DropDownStyle = ComboBoxStyle.DropDownList });
        var defect = dialog.Add("Неисправность", new TextBox { MaxLength = 255 });
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;
        if (equipment.SelectedValue == null || string.IsNullOrWhiteSpace(defect.Text))
            throw new Exception("Выберите инвентарь и опишите неисправность.");
        App.Store.NewRepair(Convert.ToInt32(equipment.SelectedValue), defect.Text.Trim());
        _ = LoadData();
    }
    private void AssignMaster()
    {
        int id = SelectedId("repair_id");
        var masters = App.Store.Masters();
        using var dialog = new EntryDialog("Назначить мастера");
        var master = dialog.Add("Мастер", new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = masters, DisplayMember = "name", ValueMember = "user_id" });
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;
        if (master.SelectedValue is not int user)
            throw new Exception("Нет активного мастера.");
        App.Rentals.AssignMaster(id, user);
        _ = LoadData();
    }
    private void RepairStep()
    {
        var row = Row(grid);
        int id = Convert.ToInt32(row["repair_id"]);
        string current = row["status"].ToString()!;
        string[] next = current switch
        {
            "Требует ремонта" => ["На диагностике"],
            "На диагностике" => ["В ремонте", "Ремонт невозможен"],
            "В ремонте" => ["На проверке после ремонта"],
            "На проверке после ремонта" => ["Завершён", "На диагностике"],
            _ => []
        };
        if (next.Length == 0)
            throw new Exception("Ремонт уже завершён.");
        using var dialog = new EntryDialog("Ремонт № " + id);
        var diagnosis = dialog.Add("Диагностика", new TextBox { Text = row["diagnosis"].ToString(), MaxLength = 255 });
        var result = dialog.Add("Результат", new TextBox { Text = row["result"].ToString(), MaxLength = 255 });
        var state = dialog.Add("Следующий этап", new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList });
        state.Items.AddRange(next);
        state.SelectedIndex = 0;
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;
        App.Rentals.RepairStep(id, state.Text, diagnosis.Text.Trim(), result.Text.Trim());
        _ = LoadData();
    }

    private void InitializeComponent()
    {

    }

    private void Print()
    {
        var selected = Row(grid);
        int id;
        if (kind == "Договоры")
            id = Convert.ToInt32(selected["rental_id"]);
        else
        {
            var payment = App.Store.Payment(Convert.ToInt32(selected["payment_id"]));
            id = Convert.ToInt32(payment["rental_id"]);
        }
        var rental = App.Store.Rental(id);
        var equipment = App.Store.EquipmentItem(Convert.ToInt32(rental["equipment_id"]));
        var person = App.Store.Client(Convert.ToInt32(rental["user_id"]));
        string name = $"{person["last_name"]} {person["first_name"]} {person["patronymic"]}";
        string title = kind == "Договоры" ? "ДОГОВОР ПРОКАТА № " + selected["contract_number"] : "УЧЕБНАЯ КВИТАНЦИЯ № " + selected["receipt_number"];
        var text = new StringBuilder();
        text.AppendLine("СПОРТПРОКАТ");
        text.AppendLine(title);
        text.AppendLine(App.Settings.PickupAddress);
        text.AppendLine();
        text.AppendLine("Клиент: " + name);
        text.AppendLine("Телефон: " + person["phone"]);
        text.AppendLine("Аренда № " + id);
        text.AppendLine($"Инвентарь: {equipment["equipment_name"]}, номер {equipment["inventory_number"]}");
        text.AppendLine($"Период: {rental["starts_at"]:dd.MM.yyyy HH:mm} – {rental["ends_at"]:dd.MM.yyyy HH:mm}");
        text.AppendLine($"Стоимость аренды: {rental["total_amount"]:N2} руб.");
        if (kind == "Чеки")
        {
            var payment = App.Store.Payment(Convert.ToInt32(selected["payment_id"]));
            text.AppendLine($"Платёж: {payment["payment_type"]}. Сумма: {payment["amount"]:N2} руб. Дата: {payment["paid_at"]}");
            text.AppendLine("Учебный документ. Не является фискальным чеком.");
        }
        else
        {
            text.AppendLine("Клиент обязуется вернуть инвентарь в указанный срок. При выдаче и возврате проводится осмотр.");
            text.AppendLine("Возмещение ущерба оформляется отдельно с указанием повреждения и согласованной суммы.");
            text.AppendLine("Подпись клиента: __________________  Подпись сотрудника: __________________");
            text.AppendLine("Подписание в системе: " + (selected.IsNull("signed_at") ? "не подтверждено" : selected["signed_at"].ToString()));
        }
        PrintService.Preview(this, title, text.ToString());
    }
}
