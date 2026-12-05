using otp_lab_25;
using Unity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Serilog;
using System.Configuration;

static class Program
{
    [STAThread]

    static void Main()
    {
        var configuration = new ConfigurationBuilder().SetBasePath(AppContext.BaseDirectory)
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: true)
    .Build();

        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .CreateLogger();

        try
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            var container = ContainerConfig.GetContainer();
            Application.Run((MainForm)container.Resolve(typeof(MainForm)));
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Приложение упало при запуске!");
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }
}