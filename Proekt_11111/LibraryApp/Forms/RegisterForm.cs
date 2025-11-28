using LibraryApp.Services;

namespace LibraryApp.Forms;

public partial class RegisterForm : Form
{
    private readonly AccessRepository _repository;

    public RegisterForm(AccessRepository repository)
    {
        _repository = repository;
        InitializeComponent();
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        if (!string.Equals(txtPassword.Text, txtConfirmPassword.Text, StringComparison.Ordinal))
        {
            MessageBox.Show(this, "Пароли не совпадают.", "Регистрация",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var success = _repository.RegisterUser(txtFullName.Text, txtEmail.Text, txtPassword.Text, out var error);
        if (!success)
        {
            MessageBox.Show(this, error ?? "Не удалось создать пользователя.",
                "Регистрация", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}







