using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using D17_Navigation.Navigation;
using D17_Navigation.ViewModels;
using D17_Navigation.Views;

namespace D17_Navigation;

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

        var win = provider.GetRequiredService<ShellWindow>();

        app.Run(win);
    }
}
