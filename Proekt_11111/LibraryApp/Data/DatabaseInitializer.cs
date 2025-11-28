using System.Data.OleDb;
using System.Runtime.InteropServices;
using LibraryApp.Services;

namespace LibraryApp.Data;

internal static class DatabaseInitializer
{
    private static readonly string DataDirectory =
        Path.Combine(AppContext.BaseDirectory, "DataFiles");

    private static readonly string DatabaseFilePath =
        Path.Combine(DataDirectory, "LibraryDB.mdb");

    public static string EnsureAndGetConnectionString()
    {
        Directory.CreateDirectory(DataDirectory);

        if (!File.Exists(DatabaseFilePath))
        {
            CreateEmptyDatabase();
        }

        using var connection = new OleDbConnection(ConnectionString);
        connection.Open();
        EnsureUsersTable(connection);
        EnsureBooksTable(connection);
        SeedAdminAccount(connection);
        SeedSampleReader(connection);
        EnsureAdminFlag(connection);

        return ConnectionString;
    }

    private static string ConnectionString =>
        $"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={DatabaseFilePath};";

    private static void CreateEmptyDatabase()
    {
        var catalogType = Type.GetTypeFromProgID("ADOX.Catalog", throwOnError: false);
        if (catalogType is null)
        {
            throw new InvalidOperationException(
                "Не удалось создать базу Access. Убедитесь, что установлен компонент ADOX.");
        }

        dynamic? catalogInstance = null;
        try
        {
            catalogInstance = Activator.CreateInstance(catalogType);
            catalogInstance?.Create(
                $"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={DatabaseFilePath};Jet OLEDB:Engine Type=5");
        }
        finally
        {
            if (catalogInstance != null)
            {
                Marshal.FinalReleaseComObject(catalogInstance);
            }
        }
    }

    private static void EnsureUsersTable(OleDbConnection connection)
    {
        const string createUsersTable = """
            CREATE TABLE Users (
                Id AUTOINCREMENT PRIMARY KEY,
                FullName TEXT(100) NOT NULL,
                Email TEXT(100) NOT NULL UNIQUE,
                PasswordHash TEXT(64) NOT NULL,
                IsAdmin YESNO NOT NULL
            )
            """;

        ExecuteCreateIfMissing(connection, "Users", createUsersTable);
        EnsureIsAdminColumn(connection);
    }

    private static void EnsureBooksTable(OleDbConnection connection)
    {
        const string createBooksTable = """
            CREATE TABLE Books (
                Id AUTOINCREMENT PRIMARY KEY,
                Title TEXT(150) NOT NULL,
                Author TEXT(100) NOT NULL,
                Category TEXT(80),
                PublishYear INTEGER,
                Available YESNO NOT NULL
            )
            """;

        ExecuteCreateIfMissing(connection, "Books", createBooksTable);
    }

    private static void SeedAdminAccount(OleDbConnection connection)
    {
        using var checkCmd = connection.CreateCommand();
        checkCmd.CommandText = "SELECT COUNT(*) FROM Users";
        var existing = Convert.ToInt32(checkCmd.ExecuteScalar());
        if (existing > 0)
        {
            return;
        }

        using var insertCmd = connection.CreateCommand();
        insertCmd.CommandText =
            "INSERT INTO Users (FullName, Email, PasswordHash, IsAdmin) VALUES (?, ?, ?, ?)";
        insertCmd.Parameters.AddWithValue("@FullName", "Администратор");
        insertCmd.Parameters.AddWithValue("@Email", "admin@library.local");
        insertCmd.Parameters.AddWithValue("@PasswordHash",
            PasswordService.HashPassword("admin123"));
        insertCmd.Parameters.AddWithValue("@IsAdmin", true);
        insertCmd.ExecuteNonQuery();
    }

    private static void SeedSampleReader(OleDbConnection connection)
    {
        using var checkCmd = connection.CreateCommand();
        checkCmd.CommandText = "SELECT COUNT(*) FROM Users WHERE Email = ?";
        checkCmd.Parameters.AddWithValue("@Email", "reader@library.local");
        var exists = Convert.ToInt32(checkCmd.ExecuteScalar());
        if (exists > 0)
        {
            return;
        }

        using var insertCmd = connection.CreateCommand();
        insertCmd.CommandText =
            "INSERT INTO Users (FullName, Email, PasswordHash, IsAdmin) VALUES (?, ?, ?, ?)";
        insertCmd.Parameters.AddWithValue("@FullName", "Читатель");
        insertCmd.Parameters.AddWithValue("@Email", "reader@library.local");
        insertCmd.Parameters.AddWithValue("@PasswordHash",
            PasswordService.HashPassword("reader123"));
        insertCmd.Parameters.AddWithValue("@IsAdmin", false);
        insertCmd.ExecuteNonQuery();
    }

    private static void EnsureIsAdminColumn(OleDbConnection connection)
    {
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "ALTER TABLE Users ADD COLUMN IsAdmin YESNO NOT NULL DEFAULT 0";
        try
        {
            cmd.ExecuteNonQuery();
        }
        catch (OleDbException ex) when (IsDuplicateColumn(ex))
        {
            // Колонка уже существует.
        }
    }

    private static void ExecuteCreateIfMissing(
        OleDbConnection connection,
        string tableName,
        string createSql)
    {
        using var createCmd = connection.CreateCommand();
        createCmd.CommandText = createSql;
        try
        {
            createCmd.ExecuteNonQuery();
        }
        catch (OleDbException ex) when (IsAlreadyExists(ex))
        {
            // Таблица уже создана — просто продолжаем работать.
        }
    }

    private static bool IsAlreadyExists(OleDbException ex) =>
        ex.Message.Contains("already exists", StringComparison.OrdinalIgnoreCase);

    private static bool IsDuplicateColumn(OleDbException ex) =>
        ex.Message.Contains("duplicate", StringComparison.OrdinalIgnoreCase) ||
        ex.Message.Contains("already", StringComparison.OrdinalIgnoreCase);

    private static void EnsureAdminFlag(OleDbConnection connection)
    {
        using var cmd = connection.CreateCommand();
        cmd.CommandText =
            "UPDATE Users SET IsAdmin = True WHERE Email = 'admin@library.local'";
        cmd.ExecuteNonQuery();
    }
}

