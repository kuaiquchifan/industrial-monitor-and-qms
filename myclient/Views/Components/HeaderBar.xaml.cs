using System.Windows;
using System.Windows.Controls;

namespace myclient.Views.Components;

public partial class HeaderBar : UserControl
{
    public static readonly DependencyProperty PageTitleProperty =
        DependencyProperty.Register(
            nameof(PageTitle),
            typeof(string),
            typeof(HeaderBar),
            new PropertyMetadata("首页"));

    public string PageTitle
    {
        get => (string)GetValue(PageTitleProperty);
        set => SetValue(PageTitleProperty, value);
    }

    public HeaderBar() => InitializeComponent();
}