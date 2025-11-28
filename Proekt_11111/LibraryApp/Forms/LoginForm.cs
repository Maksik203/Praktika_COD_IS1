using LibraryApp.Models;
using LibraryApp.Services;

namespace LibraryApp.Forms;

public partial class LoginForm : Form
{
    private readonly AccessRepository _repository;

    public LoginForm(AccessRepository repository)
    {
        _repository = repository;
        InitializeComponent();
    }

    private void LoginButton_Click(object? sender, EventArgs e)
    {
        var success = _repository.TryLogin(txtEmail.Text, txtPassword.Text, out var user, out var error);
        if (!success || user is null)
        {
            MessageBox.Show(this, error ?? "Ошибка авторизации.", "Вход в систему",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Hide();
        if (user.IsAdmin)
        {
            using var adminForm = new MainForm(_repository, user);
            adminForm.ShowDialog(this);
        }
        else
        {
            using var readerForm = new ReaderForm(_repository, user);
            readerForm.ShowDialog(this);
        }
        txtPassword.Clear();
        Show();
    }

    private void RegisterButton_Click(object? sender, EventArgs e)
    {
        using var registerForm = new RegisterForm(_repository);
        if (registerForm.ShowDialog(this) == DialogResult.OK)
        {
            MessageBox.Show(this, "Учетная запись создана. Выполните вход.",
                "Регистрация завершена", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void AutofillAdmin_Click(object? sender, EventArgs e)
    {
        txtEmail.Text = "admin@library.local";
        txtPassword.Text = "admin123";
    }

    private void AutofillReader_Click(object? sender, EventArgs e)
    {
        txtEmail.Text = "reader@library.local";
        txtPassword.Text = "reader123";
    }
}





