using ReactiveUI;

namespace myclient.ViewModels;

public partial class MainViewModel : ReactiveObject, IScreen
{
    public RoutingState Router { get; } = new();
    public MainViewModel()
    {
        
    }
}