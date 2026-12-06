using System.Windows;
using myclient.ViewModels;

namespace myclient.Views;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;

    }
}