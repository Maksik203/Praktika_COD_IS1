namespace LibraryApp.Forms;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null!;
    private TextBox txtEmail = null!;
    private TextBox txtPassword = null!;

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
        Text = "Система учета библиотеке - вход";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(420, 320);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var mainPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 7,
            Padding = new Padding(20),
        };

        var titleLabel = new Label
        {
            Text = "Система учета книг",
            Font = new Font("Segoe UI", 15F, FontStyle.Bold),
            Dock = DockStyle.Top,
            TextAlign = ContentAlignment.MiddleCenter,
            Height = 40
        };

        var emailLabel = new Label
        {
            Text = "E-mail",
            Dock = DockStyle.Fill
        };

        txtEmail = new TextBox
        {
            PlaceholderText = "Например: reader@library.ru",
            Dock = DockStyle.Fill
        };

        var passwordLabel = new Label
        {
            Text = "Пароль",
            Dock = DockStyle.Fill
        };

        txtPassword = new TextBox
        {
            UseSystemPasswordChar = true,
            Dock = DockStyle.Fill
        };

        var buttonsPanel = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.LeftToRight,
            Dock = DockStyle.Fill,
            AutoSize = true
        };

        var loginButton = new Button
        {
            Text = "Войти",
            Width = 100
        };
        loginButton.Click += LoginButton_Click;

        var registerButton = new Button
        {
            Text = "Регистрация",
            Width = 120
        };
        registerButton.Click += RegisterButton_Click;

        buttonsPanel.Controls.Add(loginButton);
        buttonsPanel.Controls.Add(registerButton);

        var autofillPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            AutoSize = true
        };

        var autoAdminButton = new Button
        {
            Text = "Админ (авто)",
            Width = 120
        };
        autoAdminButton.Click += AutofillAdmin_Click;

        var autoReaderButton = new Button
        {
            Text = "Читатель (авто)",
            Width = 140
        };
        autoReaderButton.Click += AutofillReader_Click;

        autofillPanel.Controls.Add(autoAdminButton);
        autofillPanel.Controls.Add(autoReaderButton);

        mainPanel.Controls.Add(titleLabel);
        mainPanel.Controls.Add(emailLabel);
        mainPanel.Controls.Add(txtEmail);
        mainPanel.Controls.Add(passwordLabel);
        mainPanel.Controls.Add(txtPassword);
        mainPanel.Controls.Add(autofillPanel);
        mainPanel.Controls.Add(buttonsPanel);

        Controls.Add(mainPanel);
    }
}

