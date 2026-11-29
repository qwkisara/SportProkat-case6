#nullable enable
namespace SportProkat.Views;

partial class AdminScreen
{
    private DataGridView log = null!;
    private DateTimePicker date = null!;
    private Label stats = null!;
    private FlowLayoutPanel tools = null!;
    private Label dateLabel = null!;
    private Button reloadButton = null!;

    private void InitializeComponent()
    {
        log = new DataGridView();
        date = new DateTimePicker();
        stats = new Label();
        tools = new FlowLayoutPanel();
        dateLabel = new Label();
        reloadButton = new Button();
        ((System.ComponentModel.ISupportInitialize)Errors).BeginInit();
        ((System.ComponentModel.ISupportInitialize)log).BeginInit();
        tools.SuspendLayout();
        SuspendLayout();
        // 
        // Progress
        // 
        Progress.Size = new Size(0, 5);
        // 
        // Result
        // 
        Result.Location = new Point(0, -30);
        Result.Size = new Size(0, 30);
        // 
        // log
        // 
        log.AllowUserToAddRows = false;
        log.AllowUserToDeleteRows = false;
        log.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        log.BackgroundColor = Color.White;
        log.Dock = DockStyle.Fill;
        log.Location = new Point(0, 158);
        log.MultiSelect = false;
        log.Name = "log";
        log.ReadOnly = true;
        log.RowHeadersVisible = false;
        log.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        log.Size = new Size(0, 0);
        log.TabIndex = 2;
        // 
        // date
        // 
        date.Format = DateTimePickerFormat.Short;
        date.Location = new Point(7, 34);
        date.Name = "date";
        date.Size = new Size(140, 25);
        date.TabIndex = 1;
        Tips.SetToolTip(date, "Дата событий входа и выхода");
        // 
        // stats
        // 
        stats.BackColor = Color.FromArgb(235, 245, 250);
        stats.Dock = DockStyle.Top;
        stats.Location = new Point(0, 53);
        stats.Name = "stats";
        stats.Padding = new Padding(10);
        stats.Size = new Size(0, 105);
        stats.TabIndex = 1;
        stats.Text = "Статистика появится после входа администратора";
        // 
        // tools
        // 
        tools.AutoSize = true;
        tools.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tools.Controls.Add(dateLabel);
        tools.Controls.Add(date);
        tools.Controls.Add(reloadButton);
        tools.Dock = DockStyle.Top;
        tools.Location = new Point(0, 5);
        tools.Name = "tools";
        tools.Padding = new Padding(4);
        tools.Size = new Size(0, 48);
        tools.TabIndex = 0;
        // 
        // dateLabel
        // 
        dateLabel.AutoSize = true;
        dateLabel.Location = new Point(7, 12);
        dateLabel.Margin = new Padding(3, 8, 8, 0);
        dateLabel.Name = "dateLabel";
        dateLabel.Size = new Size(107, 19);
        dateLabel.TabIndex = 0;
        dateLabel.Text = "Журнал за дату";
        // 
        // reloadButton
        // 
        reloadButton.AutoSize = true;
        reloadButton.FlatStyle = FlatStyle.Flat;
        reloadButton.Location = new Point(7, 65);
        reloadButton.MinimumSize = new Size(140, 34);
        reloadButton.Name = "reloadButton";
        reloadButton.Size = new Size(140, 34);
        reloadButton.TabIndex = 2;
        reloadButton.Text = "Обновить";
        Tips.SetToolTip(reloadButton, "Загрузить журнал за выбранную дату и статистику за сегодня");
        // 
        // AdminScreen
        // 
        Controls.Add(log);
        Controls.Add(stats);
        Controls.Add(tools);
        Name = "AdminScreen";
        Size = new Size(0, 0);
        Controls.SetChildIndex(Progress, 0);
        Controls.SetChildIndex(Result, 0);
        Controls.SetChildIndex(tools, 0);
        Controls.SetChildIndex(stats, 0);
        Controls.SetChildIndex(log, 0);
        ((System.ComponentModel.ISupportInitialize)Errors).EndInit();
        ((System.ComponentModel.ISupportInitialize)log).EndInit();
        tools.ResumeLayout(false);
        tools.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
