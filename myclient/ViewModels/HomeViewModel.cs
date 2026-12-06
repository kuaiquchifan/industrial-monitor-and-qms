using ReactiveUI;
using ReactiveUI.Primitives;
using Microsoft.Extensions.DependencyInjection;

namespace myclient.ViewModels;

public partial class HomeViewModel : ReactiveObject, IRoutableViewModel
{
    private string _title = "Industrial Monitor & QMS";
    private string _description = "Welcome to the Industrial Monitoring System";
    private string _userName = "访客";
    public string UrlPathSegment => "home";
    public IScreen HostScreen { get; }
    private readonly IServiceProvider _serviceProvider;
    public string Title
    {
        get => _title;
        set => this.RaiseAndSetIfChanged(ref _title, value);
    }

    public string Description
    {
        get => _description;
        set => this.RaiseAndSetIfChanged(ref _description, value);
    }
    public string UserName
    {
        get => _userName;
        set => this.RaiseAndSetIfChanged(ref _userName, value);
    }

    public ReactiveCommand<RxVoid, RxVoid> RefreshCommand { get; }
    public ReactiveCommand<RxVoid, IRoutableViewModel> OpenLoginCommand { get; }
    public ReactiveCommand<RxVoid, IRoutableViewModel> OpenRegisterCommand { get; }
    public HomeViewModel(IScreen hostScreen, IServiceProvider serviceProvider)
    {
        HostScreen = hostScreen;
        _serviceProvider = serviceProvider;
        RefreshCommand = ReactiveCommand.Create(() => { });

        OpenRegisterCommand = ReactiveCommand.CreateFromObservable(() =>
            HostScreen.Router.Navigate.Execute(
                _serviceProvider.GetRequiredService<RegisterViewModel>()));

        OpenLoginCommand = ReactiveCommand.CreateFromObservable(() =>
            HostScreen.Router.Navigate.Execute(
                _serviceProvider.GetRequiredService<LoginViewModel>()));


    }
        
}