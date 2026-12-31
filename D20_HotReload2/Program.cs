using D20_HotReload2.Navigation;
using D20_HotReload2.ViewModels;
using D20_HotReload2.Views;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace D20_HotReload2;

public class Program
{
    [STAThread]
    public static void Main()
    {
        var services = new ServiceCollection();

        services.AddSingleton<INavigationService, NavigationService>();

        services.AddSingleton<ShellWindow>();
        services.AddTransient<NavView>();

        services.AddTransient<HomeView>();

        services.AddTransient<AlphaView>();
        services.AddTransient<BravoView>();
        services.AddTransient<CharlieView>();
        services.AddTransient<DeltaView>();

        services.AddSingleton<AlphaViewModel>();
        services.AddSingleton<BravoViewModel>();
        services.AddSingleton<CharlieViewModel>();
        services.AddSingleton<DeltaViewModel>();

        var provider = services.BuildServiceProvider();

        var app = new Application();

        app.Resources.MergedDictionaries.Add(ButtonStyles.Build());

        var win = provider.GetRequiredService<ShellWindow>();

        app.Run(win);
    }
}
