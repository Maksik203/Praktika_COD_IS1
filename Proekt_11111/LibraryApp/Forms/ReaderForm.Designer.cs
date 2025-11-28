namespace LibraryApp.Forms;

partial class ReaderForm
{
    private System.ComponentModel.IContainer components = null!;
    private Label lblGreeting = null!;
    private DataGridView booksGrid = null!;
    private TextBox txtSearch = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        Text = "Каталог библиотеки";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(820, 520);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(10)
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        lblGreeting = new Label
        {
            Text = "Каталог",
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        var searchPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight
        };

        txtSearch = new TextBox
        {
            Width = 220,
            PlaceholderText = "Поиск по названию/автору"
        };

        var searchButton = new Button { Text = "Найти", Width = 90 };
        searchButton.Click += SearchButton_Click;

        var resetButton = new Button { Text = "Сбросить", Width = 90 };
        resetButton.Click += ResetButton_Click;

        searchPanel.Controls.Add(txtSearch);
        searchPanel.Controls.Add(searchButton);
        searchPanel.Controls.Add(resetButton);

        booksGrid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
        };

        layout.Controls.Add(lblGreeting, 0, 0);
        layout.Controls.Add(searchPanel, 0, 1);
        layout.Controls.Add(booksGrid, 0, 2);

        Controls.Add(layout);
    }
}



