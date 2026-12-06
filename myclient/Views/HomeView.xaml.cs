using System.Windows.Controls;
using ReactiveUI;
using myclient.ViewModels;

namespace myclient.Views;

public partial class HomeView : UserControl, IViewFor<HomeViewModel>
{
    public HomeView() => InitializeComponent();

    public HomeViewModel? ViewModel
    {
        get => DataContext as HomeViewModel;
        set => DataContext = value;
    }

    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (HomeViewModel?)value;
    }
}