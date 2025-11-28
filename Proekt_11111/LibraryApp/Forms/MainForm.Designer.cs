namespace LibraryApp.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;
    private Label lblGreeting = null!;
    private DataGridView booksGrid = null!;
    private TextBox txtTitle = null!;
    private TextBox txtAuthor = null!;
    private TextBox txtCategory = null!;
    private TextBox txtYear = null!;
    private CheckBox chkAvailable = null!;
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
        Text = "Система учета книг библиотеки";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(960, 600);
        MinimumSize = new Size(960, 600);

        var mainLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(10)
        };
        mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var headerPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            AutoSize = true
        };
        headerPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        headerPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));

        lblGreeting = new Label
        {
            Text = "Здравствуйте!",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(0, 0, 10, 0)
        };

        var searchPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            AutoSize = true
        };

        txtSearch = new TextBox
        {
            Width = 200,
            PlaceholderText = "Поиск по названию/автору"
        };

        var searchButton = new Button
        {
            Text = "Найти",
            Width = 80
        };
        searchButton.Click += SearchButton_Click;

        searchPanel.Controls.Add(txtSearch);
        searchPanel.Controls.Add(searchButton);

        headerPanel.Controls.Add(lblGreeting, 0, 0);
        headerPanel.Controls.Add(searchPanel, 1, 0);

        var splitContainer = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterDistance = 320
        };

        booksGrid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false
        };
        booksGrid.CellClick += BooksGrid_CellClick;
        splitContainer.Panel1.Controls.Add(booksGrid);

        var editorLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 4,
            Padding = new Padding(10)
        };
        editorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15));
        editorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        editorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15));
        editorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));

        editorLayout.Controls.Add(new Label { Text = "Название", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
        txtTitle = new TextBox { Dock = DockStyle.Fill };
        editorLayout.Controls.Add(txtTitle, 1, 0);

        editorLayout.Controls.Add(new Label { Text = "Автор", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 2, 0);
        txtAuthor = new TextBox { Dock = DockStyle.Fill };
        editorLayout.Controls.Add(txtAuthor, 3, 0);

        editorLayout.Controls.Add(new Label { Text = "Категория", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 1);
        txtCategory = new TextBox { Dock = DockStyle.Fill };
        editorLayout.Controls.Add(txtCategory, 1, 1);

        editorLayout.Controls.Add(new Label { Text = "Год", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 2, 1);
        txtYear = new TextBox { Dock = DockStyle.Fill };
        editorLayout.Controls.Add(txtYear, 3, 1);

        editorLayout.Controls.Add(new Label { Text = "В наличии", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 2);
        chkAvailable = new CheckBox { Checked = true, Dock = DockStyle.Left };
        editorLayout.Controls.Add(chkAvailable, 1, 2);

        var buttonsPanel = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.LeftToRight,
            Dock = DockStyle.Fill,
            AutoSize = true
        };

        var addButton = new Button { Text = "Добавить", Width = 100 };
        addButton.Click += AddButton_Click;
        var updateButton = new Button { Text = "Обновить", Width = 100 };
        updateButton.Click += UpdateButton_Click;
        var deleteButton = new Button { Text = "Удалить", Width = 100 };
        deleteButton.Click += DeleteButton_Click;
        var clearButton = new Button { Text = "Очистить", Width = 100 };
        clearButton.Click += ClearButton_Click;

        buttonsPanel.Controls.Add(addButton);
        buttonsPanel.Controls.Add(updateButton);
        buttonsPanel.Controls.Add(deleteButton);
        buttonsPanel.Controls.Add(clearButton);

        editorLayout.Controls.Add(buttonsPanel, 0, 3);
        editorLayout.SetColumnSpan(buttonsPanel, 4);

        splitContainer.Panel2.Controls.Add(editorLayout);

        mainLayout.Controls.Add(headerPanel);
        mainLayout.Controls.Add(splitContainer);

        Controls.Add(mainLayout);
    }
}







