using ReactiveUI;
using ReactiveUI.Primitives;

namespace myclient.ViewModels;

public class RegisterViewModel : ReactiveObject, IRoutableViewModel
{
    private string _userName = string.Empty;
    public string UrlPathSegment => "register";
    public IScreen HostScreen { get; }

    public string UserName
    {
        get => _userName;
        set => this.RaiseAndSetIfChanged(ref _userName, value);
    }

    public ReactiveCommand<RxVoid, IRoutableViewModel> BackCommand { get; }
    public RegisterViewModel(IScreen hostScreen)
    {
        HostScreen = hostScreen;
        BackCommand = ReactiveCommand.CreateFromObservable(() =>
            HostScreen.Router.NavigateBack.Execute());
    
    }
}