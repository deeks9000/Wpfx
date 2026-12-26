using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using D16_DynamicContent.ViewModels;

namespace D16_DynamicContent;

public class Program
{
    [STAThread]
    public static void Main()
    {
        var services = new ServiceCollection();
        services.AddSingleton<MainViewModel>();
        services.AddSingleton<MainWindow>();

        var provider = services.BuildServiceProvider();

        var app = new Application();

        var win = provider.GetRequiredService<MainWindow>();

        app.Run(win);
    }
}
