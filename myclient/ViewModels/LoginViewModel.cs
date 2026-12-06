
using ReactiveUI;
using ReactiveUI.Primitives;
using System.Net.Http;
using System.Net.Http.Json;
using System.Reactive.Linq;
namespace myclient.ViewModels;

public class LoginViewModel : ReactiveObject, IRoutableViewModel
{
    private readonly HttpClient _httpClient;
    private string _userName = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;
    public string UrlPathSegment => "login";
    public IScreen HostScreen { get; }
    public string UserName
    {
        get => _userName;
        set => this.RaiseAndSetIfChanged(ref _userName, value);
    }

    public string Password
    {
        get => _password;
        set => this.RaiseAndSetIfChanged(ref _password, value);
    }
    public string ErrorMessage
    {
        get => _errorMessage;
        set => this.RaiseAndSetIfChanged(ref _errorMessage, value);
    }

    public ReactiveCommand<RxVoid, IRoutableViewModel> BackCommand { get; }
    public ReactiveCommand<RxVoid, RxVoid> LoginCommand { get; }
    
     public LoginViewModel(
        IScreen hostScreen,
        IHttpClientFactory httpClientFactory)
    {
        HostScreen = hostScreen;
        _httpClient = httpClientFactory.CreateClient("ApiClient");

        BackCommand = ReactiveCommand.CreateFromObservable(() =>
            HostScreen.Router.NavigateBack.Execute());

        LoginCommand = ReactiveCommand.CreateFromTask(LoginAsync);
        System.ObservableExtensions.Subscribe(
        LoginCommand.ThrownExceptions,
        exception =>
            ErrorMessage = $"登录请求失败：{exception.Message}");
    }

    private async Task LoginAsync()
    {
        ErrorMessage = string.Empty;

        var response = await _httpClient.PostAsJsonAsync("login", new
        {
            username = UserName.Trim(),
            password = Password
        });

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content
                .ReadFromJsonAsync<ApiErrorResponse>();

            ErrorMessage = error?.Message ?? "登录失败";
            return;
        }

        var user = await response.Content
            .ReadFromJsonAsync<LoginResponse>();

        if (user is null)
        {
            ErrorMessage = "服务器返回了无效数据";
            return;
        }

        await HostScreen.Router.Navigate
            .Execute(new UserDashboardViewModel(HostScreen));
    }
}

public sealed class LoginResponse
{
    public string Username { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

public sealed class ApiErrorResponse
{
    public string Message { get; set; } = string.Empty;
}