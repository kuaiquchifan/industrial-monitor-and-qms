using Microsoft.Extensions.DependencyInjection;
using ReactiveUI;
using Splat;
using System;
using System.Net.Http;
using System.Windows;
using myclient.ViewModels;
using myclient.Views;
using ReactiveUI.Builder;

namespace myclient;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var serviceCollection = new ServiceCollection();
        RegisterServices(serviceCollection);

        Services = serviceCollection.BuildServiceProvider();

        Locator.CurrentMutable.InitializeSplat();
        Locator.CurrentMutable.RegisterConstant<IActivationForViewFetcher>(
            new ActivationForViewFetcher());

        Locator.CurrentMutable.RegisterConstant<IPlatformOperations>(
            new PlatformOperations());
        _ = RxAppBuilder.CreateReactiveUIBuilder()
            .WithWpf()
            .BuildApp();

        RegisterReactiveViews();

        var mainViewModel = Services.GetRequiredService<MainViewModel>();

        MainWindow = new MainWindow(mainViewModel);

        MainWindow.Show();

        mainViewModel.Router
            .Navigate.Execute(Services.GetRequiredService<HomeViewModel>())
            .Subscribe();
    }

    private static void RegisterServices(IServiceCollection services)
    {
        services.AddSingleton<MainViewModel>();
        services.AddSingleton<IScreen>(provider =>
            provider.GetRequiredService<MainViewModel>());
        services.AddTransient<HomeViewModel>();
        services.AddTransient<LoginViewModel>();
        services.AddTransient<RegisterViewModel>();
        services.AddTransient<UserDashboardViewModel>();
        
        services.AddTransient<MainWindow>();
        services.AddTransient<HomeView>();
        services.AddTransient<LoginView>();
        services.AddTransient<RegisterView>();
        services.AddTransient<UserDashboardView>();
        
        services.AddHttpClient("ApiClient", client =>
        {
            client.BaseAddress = new Uri("http://localhost:8080/api/");
            client.Timeout = TimeSpan.FromSeconds(30);
        });

    }

    private static void RegisterReactiveViews()
    {
        Locator.CurrentMutable.Register(
            () => Services.GetRequiredService<HomeView>(),
            typeof(IViewFor<HomeViewModel>));

        Locator.CurrentMutable.Register(
            () => Services.GetRequiredService<LoginView>(),
            typeof(IViewFor<LoginViewModel>));
        Locator.CurrentMutable.Register(
            () => Services.GetRequiredService<RegisterView>(),
            typeof(IViewFor<RegisterViewModel>));
        Locator.CurrentMutable.Register(
            () => Services.GetRequiredService<UserDashboardView>(),
            typeof(IViewFor<UserDashboardViewModel>));
    }
}