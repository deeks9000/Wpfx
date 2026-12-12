using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using Demo_17_Navigation.Navigation;
using Demo_17_Navigation.ViewModels;
using Demo_17_Navigation.Views;

namespace Demo_17_Navigation;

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

        services.AddTransient<AccountView>();
        services.AddTransient<BasicView>();
        services.AddTransient<CardView>();
        services.AddTransient<DocumentView>();

        services.AddSingleton<AccountViewModel>(); 
        services.AddSingleton<BasicViewModel>();
        services.AddSingleton<CardViewModel>();
        services.AddSingleton<DocumentViewModel>();

        var provider = services.BuildServiceProvider();

        var app = new Application();

        app.Resources.MergedDictionaries.Add(ButtonStyles.Build());

        var mainWindow = provider.GetRequiredService<ShellWindow>();

        app.Run(mainWindow);
    }
}
