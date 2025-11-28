using System.ComponentModel;
using LibraryApp.Models;
using LibraryApp.Services;

namespace LibraryApp.Forms;

public partial class MainForm : Form
{
    private readonly AccessRepository _repository;
    private readonly User _currentUser;
    private BindingList<Book> _books = new();

    public MainForm(AccessRepository repository, User currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
        InitializeComponent();
        lblGreeting.Text = $"Здравствуйте, {_currentUser.FullName}!";
        LoadBooks();
    }

    private void LoadBooks(string? keyword = null)
    {
        var items = _repository.GetBooks(keyword);
        _books = new BindingList<Book>(items);
        booksGrid.DataSource = _books;
        booksGrid.ClearSelection();
    }

    private void AddButton_Click(object? sender, EventArgs e)
    {
        if (!TryBuildBookFromInputs(out var book))
        {
            return;
        }

        _repository.AddBook(book);
        LoadBooks();
        ClearInputs();
    }

    private void UpdateButton_Click(object? sender, EventArgs e)
    {
        if (booksGrid.CurrentRow?.DataBoundItem is not Book selected)
        {
            MessageBox.Show(this, "Выберите книгу в таблице.", "Редактирование",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (!TryBuildBookFromInputs(out var book))
        {
            return;
        }

        book.Id = selected.Id;
        _repository.UpdateBook(book);
        LoadBooks();
    }

    private void DeleteButton_Click(object? sender, EventArgs e)
    {
        if (booksGrid.CurrentRow?.DataBoundItem is not Book selected)
        {
            MessageBox.Show(this, "Выберите книгу в таблице.", "Удаление",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirm = MessageBox.Show(this,
            $"Удалить книгу «{selected.Title}»?",
            "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        _repository.DeleteBook(selected.Id);
        LoadBooks();
        ClearInputs();
    }

    private void SearchButton_Click(object? sender, EventArgs e)
    {
        LoadBooks(txtSearch.Text);
    }

    private void ClearButton_Click(object? sender, EventArgs e)
    {
        ClearInputs();
        booksGrid.ClearSelection();
    }

    private void BooksGrid_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || booksGrid.CurrentRow?.DataBoundItem is not Book book)
        {
            return;
        }

        txtTitle.Text = book.Title;
        txtAuthor.Text = book.Author;
        txtCategory.Text = book.Category;
        txtYear.Text = book.PublishYear == 0 ? string.Empty : book.PublishYear.ToString();
        chkAvailable.Checked = book.Available;
    }

    private bool TryBuildBookFromInputs(out Book book)
    {
        book = new Book
        {
            Title = txtTitle.Text.Trim(),
            Author = txtAuthor.Text.Trim(),
            Category = txtCategory.Text.Trim(),
            Available = chkAvailable.Checked
        };

        if (string.IsNullOrWhiteSpace(book.Title) || string.IsNullOrWhiteSpace(book.Author))
        {
            MessageBox.Show(this, "Заполните название и автора.", "Проверка данных",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (string.IsNullOrWhiteSpace(txtYear.Text))
        {
            book.PublishYear = 0;
        }
        else if (!int.TryParse(txtYear.Text, out var year) || year < 1000 || year > DateTime.Now.Year)
        {
            MessageBox.Show(this, "Введите корректный год издания.", "Проверка данных",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        else
        {
            book.PublishYear = year;
        }

        return true;
    }

    private void ClearInputs()
    {
        txtTitle.Clear();
        txtAuthor.Clear();
        txtCategory.Clear();
        txtYear.Clear();
        chkAvailable.Checked = true;
    }
}







