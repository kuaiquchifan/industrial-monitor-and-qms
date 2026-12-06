using System.Windows.Controls;
using ReactiveUI;
using myclient.ViewModels;

namespace myclient.Views;

public partial class RegisterView : UserControl, IViewFor<RegisterViewModel>
{
    public RegisterView() => InitializeComponent();

    public RegisterViewModel? ViewModel
    {
        get => DataContext as RegisterViewModel;
        set => DataContext = value;
    }

    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (RegisterViewModel?)value;
    }
}