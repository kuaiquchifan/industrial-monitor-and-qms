using System.Windows.Controls;
using ReactiveUI;
using myclient.ViewModels;

namespace myclient.Views;

public partial class UserDashboardView :
    UserControl,
    IViewFor<UserDashboardViewModel>
{
    public UserDashboardView()
    {
        InitializeComponent();
    }

    public UserDashboardViewModel? ViewModel
    {
        get => DataContext as UserDashboardViewModel;
        set => DataContext = value;
    }

    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (UserDashboardViewModel?)value;
    }
}