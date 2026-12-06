using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace myclient.Views.Components;

public partial class DashboardSidebar : UserControl
{
    public static readonly DependencyProperty ItemsSourceProperty =
        DependencyProperty.Register(
            nameof(ItemsSource),
            typeof(IEnumerable),
            typeof(DashboardSidebar));

    public static readonly DependencyProperty SelectedItemProperty =
        DependencyProperty.Register(
            nameof(SelectedItem),
            typeof(object),
            typeof(DashboardSidebar),
            new FrameworkPropertyMetadata(
                null,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

    public static readonly DependencyProperty UserNameProperty =
        DependencyProperty.Register(
            nameof(UserName),
            typeof(string),
            typeof(DashboardSidebar),
            new PropertyMetadata("用户"));

    public static readonly DependencyProperty LogoutCommandProperty =
        DependencyProperty.Register(
            nameof(LogoutCommand),
            typeof(ICommand),
            typeof(DashboardSidebar));

    public IEnumerable? ItemsSource
    {
        get => (IEnumerable?)GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    public object? SelectedItem
    {
        get => GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    public string UserName
    {
        get => (string)GetValue(UserNameProperty);
        set => SetValue(UserNameProperty, value);
    }

    public ICommand? LogoutCommand
    {
        get => (ICommand?)GetValue(LogoutCommandProperty);
        set => SetValue(LogoutCommandProperty, value);
    }

    public DashboardSidebar()
    {
        InitializeComponent();
    }
}