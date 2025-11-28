namespace LibraryApp.Forms;

partial class RegisterForm
{
    private System.ComponentModel.IContainer components = null!;
    private TextBox txtFullName = null!;
    private TextBox txtEmail = null!;
    private TextBox txtPassword = null!;
    private TextBox txtConfirmPassword = null!;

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
        Text = "Регистрация читателя";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(480, 320);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 5,
            Padding = new Padding(20),
            AutoSize = true
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));

        layout.Controls.Add(new Label { Text = "ФИО", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
        txtFullName = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "Например: Иванов Иван Иванович" };
        layout.Controls.Add(txtFullName, 1, 0);

        layout.Controls.Add(new Label { Text = "E-mail", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 1);
        txtEmail = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "reader@library.ru" };
        layout.Controls.Add(txtEmail, 1, 1);

        layout.Controls.Add(new Label { Text = "Пароль", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 2);
        txtPassword = new TextBox { Dock = DockStyle.Fill, UseSystemPasswordChar = true };
        layout.Controls.Add(txtPassword, 1, 2);

        layout.Controls.Add(new Label { Text = "Повторите пароль", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 3);
        txtConfirmPassword = new TextBox { Dock = DockStyle.Fill, UseSystemPasswordChar = true };
        layout.Controls.Add(txtConfirmPassword, 1, 3);

        var buttonsPanel = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.RightToLeft,
            Dock = DockStyle.Fill,
            AutoSize = true
        };

        var cancelButton = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, Width = 100 };
        var saveButton = new Button { Text = "Сохранить", Width = 100 };
        saveButton.Click += SaveButton_Click;

        buttonsPanel.Controls.Add(cancelButton);
        buttonsPanel.Controls.Add(saveButton);
        layout.Controls.Add(buttonsPanel, 0, 4);
        layout.SetColumnSpan(buttonsPanel, 2);

        AcceptButton = saveButton;
        CancelButton = cancelButton;

        Controls.Add(layout);
    }
}







