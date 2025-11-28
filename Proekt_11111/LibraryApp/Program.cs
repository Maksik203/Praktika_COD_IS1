using LibraryApp.Data;
using LibraryApp.Forms;
using LibraryApp.Services;

namespace LibraryApp;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var connectionString = DatabaseInitializer.EnsureAndGetConnectionString();
        var repository = new AccessRepository(connectionString);

        Application.Run(new LoginForm(repository));
    }
}