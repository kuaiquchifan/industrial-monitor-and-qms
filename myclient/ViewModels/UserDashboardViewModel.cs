using ReactiveUI;
using ReactiveUI.Primitives;
using System.Collections.ObjectModel;
using Microsoft.Extensions.DependencyInjection;
namespace myclient.ViewModels;

public class UserDashboardViewModel : ReactiveObject, IRoutableViewModel
{
    private string? _selectedMenu;

    public string UrlPathSegment => "dashboard";
    public IScreen HostScreen { get; }
    public string UserName { get; }
    private object? _currentModule;
    public bool HasModule => CurrentModule is not null;
    public bool ShowModulePlaceholder => HasSelection && !HasModule;

    public ObservableCollection<string> MenuItems { get; } =
    [
        "生产管理",
        "设备管理",
        "实时监控和数据采集",
        "质量管理",
        "物料管理",
        "生产数据分析",
        "报表中心"
    ];

    public object? CurrentModule
    {
        get => _currentModule;
        set
        {
            if (ReferenceEquals(_currentModule, value))
            {
                return;
            }

            if (_currentModule is IDisposable disposable)
            {
                disposable.Dispose();
            }

            this.RaiseAndSetIfChanged(ref _currentModule, value);
            this.RaisePropertyChanged(nameof(HasModule));
            this.RaisePropertyChanged(nameof(ShowModulePlaceholder));
        }
    }
    public string? SelectedMenu
    {
        get => _selectedMenu;
        set
        {
            this.RaiseAndSetIfChanged(ref _selectedMenu, value);          
            CurrentModule = value switch
            {
                "生产管理" => new ProductLineMgmViewModel(),
                "设备管理" => new EquipmentMgmViewModel(),
                "实时监控和数据采集" => new RealtimeMonitorViewModel(),
                "质量管理" => new ProductQualityMgmViewModel(),
                "物料管理" => new MaterialMgmViewModel(),
                "生产数据分析" => new ProductDataAnalysisViewModel(),
                "报表中心" => new ReportCenterViewModel(),
                _ => null
            };
            this.RaisePropertyChanged(nameof(HasModule));
            this.RaisePropertyChanged(nameof(ShowModulePlaceholder));
            this.RaisePropertyChanged(nameof(HasSelection));
            this.RaisePropertyChanged(nameof(ShowWelcome));
        }
    }

    public bool HasSelection => !string.IsNullOrEmpty(SelectedMenu);
    public bool ShowWelcome => !HasSelection;

    public ReactiveCommand<RxVoid, IRoutableViewModel> LogoutCommand { get; }
    public UserDashboardViewModel(IScreen hostScreen, string userName = "用户")
    {
        HostScreen = hostScreen;
        UserName = userName;

        LogoutCommand = ReactiveCommand.CreateFromObservable(() =>
            HostScreen.Router.Navigate.Execute(
                App.Services.GetRequiredService<HomeViewModel>()));
    }
}