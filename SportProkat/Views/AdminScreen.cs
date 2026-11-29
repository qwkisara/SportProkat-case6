namespace SportProkat.Views;

public partial class AdminScreen : UiScreen
{
    public AdminScreen()
    {
        InitializeComponent();
        ShowTable(log, tools, stats);
    }

    public AdminScreen(AppContainer app) : base(app)
    {
        if (!app.User.IsAdmin)
            throw new Exception("Доступ только администратору.");

        InitializeComponent();
        ShowTable(log, tools, stats);
        reloadButton.Click += async (_, _) => await LoadData();
        date.ValueChanged += async (_, _) => await LoadData();
        Load += async (_, _) => await LoadData();
    }

    private async Task LoadData()
    {
        if (App == null)
            return;

        await RunAsync(async () =>
        {
            DateTime from = date.Value.Date;
            var result = await Task.Run(() =>
            {
                var journal = App.Store.Journal(from);
                var statistics = App.Store.Statistics();
                return (journal, statistics);
            });

            if (IsDisposed)
                return;

            log.DataSource = result.journal;
            Headers(log);
            var row = result.statistics.Rows[0];
            stats.Text = $"Пользователей: {row["users_count"]}    Инвентаря: {row["equipment_count"]}    Активных аренд: {row["active_rentals"]}    Незавершённых ремонтов: {row["repairs_count"]}\n\nСегодня: входов — {row["logins_today"]}; оплачено — {row["paid_today"]:N2} руб.";
        });
    }
}
