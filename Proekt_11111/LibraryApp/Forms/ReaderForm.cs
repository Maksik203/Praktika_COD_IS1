using LibraryApp.Models;
using LibraryApp.Services;

namespace LibraryApp.Forms;

public partial class ReaderForm : Form
{
    private readonly AccessRepository _repository;
    private readonly User _currentUser;

    public ReaderForm(AccessRepository repository, User user)
    {
        _repository = repository;
        _currentUser = user;
        InitializeComponent();
        lblGreeting.Text = $"Добро пожаловать, {_currentUser.FullName}!";
        LoadBooks();
    }

    private void LoadBooks(string? keyword = null)
    {
        var books = _repository.GetBooks(keyword);
        booksGrid.DataSource = books;
        booksGrid.ClearSelection();
    }

    private void SearchButton_Click(object? sender, EventArgs e)
    {
        LoadBooks(txtSearch.Text);
    }

    private void ResetButton_Click(object? sender, EventArgs e)
    {
        txtSearch.Clear();
        LoadBooks();
    }
}



