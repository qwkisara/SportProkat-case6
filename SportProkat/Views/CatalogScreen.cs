using System.Data;
using SportProkat.Services;
using static SportProkat.Data.Database;

namespace SportProkat.Views;

public class CatalogScreen : UiScreen
{
    private readonly DataGridView grid = new();
    private readonly TextBox search = new() { Width = 230, PlaceholderText = "Название или номер" };
    private readonly ComboBox category = new() { Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TrackBar price = new() { Width = 220, Minimum = 0, Maximum = 1000, Value = 1000, TickFrequency = 100 };
    private readonly Label priceLabel = new() { Width = 190, Text = "До 1000 руб./час", Height = 30 };
    private DataTable table = new();
    private DataTable categories = new();
    public CatalogScreen(AppContainer app, Action<int> book) : base(app)
    {
        var tools = Toolbar();
        ShowTable(grid, tools);
        tools.Controls.Add(new Label { Text = "Поиск", AutoSize = true, Padding = new Padding(0, 6, 0, 0) });
        tools.Controls.Add(search);
        tools.Controls.Add(category);
        tools.Controls.Add(price);
        tools.Controls.Add(priceLabel);
        Tips.SetToolTip(search, "Поиск по части названия или инвентарного номера");
        Tips.SetToolTip(category, "Выберите категорию или все категории");
        Tips.SetToolTip(price, "Максимальная стоимость одного часа аренды");
        Button("Обновить", async () => await LoadData(), tools);
        Button("Excel", () => Run(() =>
        {
            if (grid.DataSource is not DataView view || view.Count == 0)
                throw new Exception("Список пуст.");
            using var dialog = new SaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", FileName = "Спортинвентарь.xlsx" };
            if (dialog.ShowDialog(this) == DialogResult.OK)
                ExportService.Excel(view.ToTable(), dialog.FileName);
        }), tools);
        if (app.User.IsClient || app.User.IsStaff)
            Button("Бронировать", () => Run(() => book(Convert.ToInt32(Row(grid)["equipment_id"]))), tools);
        if (app.User.IsStaff)
        {
            Button("Добавить", () => Run(() => EditEquipment(null)), tools);
            Button("Изменить", () => Run(() => EditEquipment(Row(grid))), tools);
            Button("Списать", () => Run(() =>
            {
                var row = Row(grid);
                using var dialog = new EntryDialog("Списание инвентаря");
                var reason = dialog.Add("Причина", new TextBox { MaxLength = 255 });
                if (dialog.ShowDialog(this) != DialogResult.OK || !Confirm($"Списать {row["equipment_name"]}?"))
                    return;
                app.Rentals.WriteOff(Convert.ToInt32(row["equipment_id"]), reason.Text.Trim());
                _ = LoadData();
            }), tools);
        }
        if (app.User.IsAdmin)
            Button("Удалить", () => Run(() =>
        {
            var row = Row(grid);
            if (!Confirm($"Удалить инвентарь «{row["equipment_name"]}»?"))
                return;
            app.Store.DeleteEquipment(Convert.ToInt32(row["equipment_id"]));
            _ = LoadData();
        }), tools);
        search.TextChanged += (_, _) => Filter();
        category.SelectedValueChanged += (_, _) => Filter();
        price.Scroll += (_, _) => Filter();
        Load += async (_, _) => await LoadData();
    }
    private async Task LoadData() => await RunAsync(async () =>
    {
        var loaded = await Task.Run(() =>
        {
            var a = App.Store.Equipment();
            var b = App.Store.Categories();
            return (a, b);
        });
        table = loaded.a;
        categories = loaded.b;
        var filterCategories = categories.Copy();
        var all = filterCategories.NewRow();
        all["category_id"] = 0;
        all["category_name"] = "Все категории";
        filterCategories.Rows.InsertAt(all, 0);
        category.DisplayMember = "category_name";
        category.ValueMember = "category_id";
        category.DataSource = filterCategories;
        decimal max = table.Rows.Count == 0 ? 1000 : table.AsEnumerable().Max(r => r.Field<decimal>("hourly_rate"));
        price.Maximum = (int)Math.Min(int.MaxValue, Math.Max(1000, Math.Ceiling(max)));
        price.Value = price.Maximum;
        price.TickFrequency = Math.Max(1, price.Maximum / 10);
        Filter();
    });
    private void Filter()
    {
        if (table.Columns.Count == 0)
            return;
        // LINQ не требует экранировать символы поиска для RowFilter.
        string text = search.Text.Trim();
        int cat = category.SelectedValue is int id ? id : 0;
        var rows = table.AsEnumerable().Where(r =>
            (r["equipment_name"].ToString()!.Contains(text, StringComparison.OrdinalIgnoreCase) || r["inventory_number"].ToString()!.Contains(text, StringComparison.OrdinalIgnoreCase)) &&
            (cat == 0 || Convert.ToInt32(r["category_id"]) == cat) && Convert.ToDecimal(r["hourly_rate"]) <= price.Value);
        var filtered = table.Clone();
        foreach (var row in rows)
            filtered.ImportRow(row);
        grid.DataSource = filtered.DefaultView;
        Headers(grid);
        priceLabel.Text = $"До {price.Value} руб./час";
        Result.Text = $"Найдено: {filtered.Rows.Count}";
    }

    private void InitializeComponent()
    {

    }

    private void EditEquipment(DataRow? row)
    {
        if (!App.User.IsStaff)
            throw new Exception("Недостаточно прав.");
        using var dialog = new EntryDialog(row == null ? "Добавить инвентарь" : "Изменить инвентарь");
        var name = dialog.Add("Наименование", new TextBox { Text = row?["equipment_name"].ToString() ?? "", MaxLength = 120 });
        var number = dialog.Add("Инвентарный номер", new TextBox { Text = row?["inventory_number"].ToString() ?? "", MaxLength = 30 });
        var cat = dialog.Add("Категория", new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = categories.Copy(), DisplayMember = "category_name", ValueMember = "category_id" });
        if (row != null)
            cat.SelectedValue = row["category_id"];
        var rate = dialog.Add("Тариф, руб./час", new NumericUpDown { Minimum = 0.01M, Maximum = 99999999.99M, DecimalPlaces = 2, Value = row == null ? 100 : Convert.ToDecimal(row["hourly_rate"]) });
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;
        if (string.IsNullOrWhiteSpace(name.Text) || string.IsNullOrWhiteSpace(number.Text) || cat.SelectedValue == null)
            throw new Exception("Заполните все поля.");
        if (!Confirm("Сохранить инвентарь «" + name.Text + "»?"))
            return;
        App.Store.SaveEquipment(row == null ? null : Convert.ToInt32(row["equipment_id"]), Convert.ToInt32(cat.SelectedValue), number.Text.Trim(), name.Text.Trim(), rate.Value);
        _ = LoadData();
    }
}
