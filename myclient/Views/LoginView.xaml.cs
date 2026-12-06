using System.Windows.Controls;
using ReactiveUI;
using myclient.ViewModels;

namespace myclient.Views;

public partial class LoginView : UserControl, IViewFor<LoginViewModel>
{
    public LoginView() => InitializeComponent();

    public LoginViewModel? ViewModel
    {
        get => DataContext as LoginViewModel;
        set => DataContext = value;
    }

    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (LoginViewModel?)value;
    }
}