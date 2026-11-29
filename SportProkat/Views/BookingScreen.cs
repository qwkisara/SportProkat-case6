using System.Data;
using static SportProkat.Data.Database;

namespace SportProkat.Views;

public class BookingScreen : UiScreen
{
    private readonly ComboBox equipment = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox client = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DateTimePicker start = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "dd.MM.yyyy HH:mm", Value = DateTime.Now.AddMinutes(5) };
    private readonly NumericUpDown hours = new() { Minimum = 1, Maximum = 720, Value = 1 };
    private readonly Label cost = new() { Width = 750, Height = 55 };
    private DataTable equipmentTable = new();
    private readonly int selectedEquipment;
    public BookingScreen(AppContainer app, int equipmentId, Action done) : base(app)
    {
        selectedEquipment = equipmentId;
        Body.Controls.Add(new Label { Text = "Оформление аренды", Width = 650, Height = 50, Font = new Font("Segoe UI", 18) });
        Field("Инвентарь", equipment);
        if (app.User.IsStaff)
            Field("Клиент", client);
        Field("Начало аренды", start);
        Field("Количество часов", hours);
        Body.Controls.Add(cost);
        Tips.SetToolTip(hours, "Оплата за полные часы; минимум один час");
        Tips.SetToolTip(cost, "Полная стоимость и предоплата 50 %");
        equipment.SelectedValueChanged += (_, _) => Calculate();
        hours.ValueChanged += (_, _) => Calculate();
        Button("Забронировать", async () => await RunAsync(async () =>
        {
            if (equipment.SelectedValue is not int eq)
                throw new Exception("Выберите инвентарь.");
            int user = app.User.UserId;
            if (app.User.IsStaff)
                user = client.SelectedValue is int id ? id : throw new Exception("Выберите клиента.");
            DateTime from = start.Value, to = from.AddHours((double)hours.Value);
            long rental = await Task.Run(() => app.Rentals.CreateRental(user, eq, from, to));
            MessageBox.Show(this, $"Создана аренда № {rental}. Для подтверждения нужна предоплата 50 %. Откройте раздел платежей.\nПункт: {app.Settings.PickupAddress}\nНачало: {from:dd.MM.yyyy HH:mm}");
            done();
        }));
        Button("Назад", done);
        Load += async (_, _) => await RunAsync(async () =>
        {
            equipmentTable = await Task.Run(() => app.Store.AvailableEquipment());
            equipment.DisplayMember = "equipment_label";
            equipment.ValueMember = "equipment_id";
            equipment.DataSource = equipmentTable;
            if (selectedEquipment != 0)
                equipment.SelectedValue = selectedEquipment;
            if (app.User.IsStaff)
            {
                var clients = await Task.Run(() => app.Store.Clients());
                client.DisplayMember = "name";
                client.ValueMember = "user_id";
                client.DataSource = clients;
            }
            Calculate();
        });
    }
    private void Calculate()
    {
        if (equipment.SelectedItem is not DataRowView row)
            return;
        decimal full = Convert.ToDecimal(row["hourly_rate"]) * hours.Value;
        cost.Text = $"Стоимость: {full:N2} руб.   Предоплата 50 %: {Math.Round(full / 2, 2, MidpointRounding.AwayFromZero):N2} руб.";
    }

    private void InitializeComponent()
    {

    }
}
