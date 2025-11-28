using System.Data;
using System.Data.OleDb;
using LibraryApp.Models;

namespace LibraryApp.Services;

public class AccessRepository
{
    private readonly string _connectionString;

    public AccessRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public bool TryLogin(string email, string password, out User? user, out string? error)
    {
        user = null;
        error = null;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            error = "Введите e-mail и пароль.";
            return false;
        }

        using var connection = CreateConnection();
        connection.Open();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Id, FullName, Email, PasswordHash, IsAdmin FROM Users WHERE Email = ?";
        cmd.Parameters.AddWithValue("@Email", email.Trim());

        using var reader = cmd.ExecuteReader(CommandBehavior.SingleRow);
        if (!reader.Read())
        {
            error = "Пользователь не найден.";
            return false;
        }

        var storedHash = reader.GetString(reader.GetOrdinal("PasswordHash"));
        if (!PasswordService.VerifyPassword(password, storedHash))
        {
            error = "Неверный пароль.";
            return false;
        }

        user = new User
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            FullName = reader.GetString(reader.GetOrdinal("FullName")),
            Email = reader.GetString(reader.GetOrdinal("Email")),
            IsAdmin = reader.GetBoolean(reader.GetOrdinal("IsAdmin"))
        };

        return true;
    }

    public bool RegisterUser(string fullName, string email, string password, out string? error)
    {
        error = null;

        if (string.IsNullOrWhiteSpace(fullName) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            error = "Все поля обязательны.";
            return false;
        }

        using var connection = CreateConnection();
        connection.Open();

        if (IsEmailTaken(connection, email))
        {
            error = "Такой e-mail уже зарегистрирован.";
            return false;
        }

        using var cmd = connection.CreateCommand();
        cmd.CommandText =
            "INSERT INTO Users (FullName, Email, PasswordHash, IsAdmin) VALUES (?, ?, ?, ?)";
        cmd.Parameters.AddWithValue("@FullName", fullName.Trim());
        cmd.Parameters.AddWithValue("@Email", email.Trim());
        cmd.Parameters.AddWithValue("@PasswordHash", PasswordService.HashPassword(password));
        cmd.Parameters.AddWithValue("@IsAdmin", false);
        cmd.ExecuteNonQuery();

        return true;
    }

    public List<Book> GetBooks(string? keyword = null)
    {
        using var connection = CreateConnection();
        connection.Open();

        using var cmd = connection.CreateCommand();
        if (string.IsNullOrWhiteSpace(keyword))
        {
            cmd.CommandText =
                "SELECT Id, Title, Author, Category, PublishYear, Available FROM Books ORDER BY Title";
        }
        else
        {
            cmd.CommandText =
                """
                SELECT Id, Title, Author, Category, PublishYear, Available
                FROM Books
                WHERE Title LIKE ? OR Author LIKE ? OR Category LIKE ?
                ORDER BY Title
                """;
            var searchPattern = $"%{keyword.Trim()}%";
            cmd.Parameters.AddWithValue("@Title", searchPattern);
            cmd.Parameters.AddWithValue("@Author", searchPattern);
            cmd.Parameters.AddWithValue("@Category", searchPattern);
        }

        using var reader = cmd.ExecuteReader();
        var result = new List<Book>();
        while (reader.Read())
        {
            result.Add(MapBook(reader));
        }

        return result;
    }

    public void AddBook(Book book)
    {
        using var connection = CreateConnection();
        connection.Open();

        using var cmd = connection.CreateCommand();
        cmd.CommandText =
            """
            INSERT INTO Books (Title, Author, Category, PublishYear, Available)
            VALUES (?, ?, ?, ?, ?)
            """;
        cmd.Parameters.AddWithValue("@Title", book.Title.Trim());
        cmd.Parameters.AddWithValue("@Author", book.Author.Trim());
        cmd.Parameters.AddWithValue("@Category", string.IsNullOrWhiteSpace(book.Category) ? DBNull.Value : book.Category.Trim());
        cmd.Parameters.AddWithValue("@PublishYear", book.PublishYear == 0 ? DBNull.Value : book.PublishYear);
        cmd.Parameters.AddWithValue("@Available", book.Available);
        cmd.ExecuteNonQuery();
    }

    public void UpdateBook(Book book)
    {
        using var connection = CreateConnection();
        connection.Open();

        using var cmd = connection.CreateCommand();
        cmd.CommandText =
            """
            UPDATE Books
            SET Title = ?, Author = ?, Category = ?, PublishYear = ?, Available = ?
            WHERE Id = ?
            """;
        cmd.Parameters.AddWithValue("@Title", book.Title.Trim());
        cmd.Parameters.AddWithValue("@Author", book.Author.Trim());
        cmd.Parameters.AddWithValue("@Category", string.IsNullOrWhiteSpace(book.Category) ? DBNull.Value : book.Category.Trim());
        cmd.Parameters.AddWithValue("@PublishYear", book.PublishYear == 0 ? DBNull.Value : book.PublishYear);
        cmd.Parameters.AddWithValue("@Available", book.Available);
        cmd.Parameters.AddWithValue("@Id", book.Id);
        cmd.ExecuteNonQuery();
    }

    public void DeleteBook(int id)
    {
        using var connection = CreateConnection();
        connection.Open();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = "DELETE FROM Books WHERE Id = ?";
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.ExecuteNonQuery();
    }

    private bool IsEmailTaken(OleDbConnection connection, string email)
    {
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Users WHERE Email = ?";
        cmd.Parameters.AddWithValue("@Email", email.Trim());
        var count = Convert.ToInt32(cmd.ExecuteScalar());
        return count > 0;
    }

    private static Book MapBook(OleDbDataReader reader) =>
        new()
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            Title = reader.GetString(reader.GetOrdinal("Title")),
            Author = reader.GetString(reader.GetOrdinal("Author")),
            Category = reader.IsDBNull(reader.GetOrdinal("Category"))
                ? string.Empty
                : reader.GetString(reader.GetOrdinal("Category")),
            PublishYear = reader.IsDBNull(reader.GetOrdinal("PublishYear"))
                ? 0
                : reader.GetInt32(reader.GetOrdinal("PublishYear")),
            Available = reader.GetBoolean(reader.GetOrdinal("Available"))
        };

    private OleDbConnection CreateConnection() => new(_connectionString);
}

