using TodoMauiApp.Services;

namespace TodoMauiApp.Views;

public partial class SignInPage : ContentPage
{
    public SignInPage()
    {
        InitializeComponent();
    }

    private async void OnSignInClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(EmailEntry.Text) ||
            string.IsNullOrWhiteSpace(PasswordEntry.Text))
        {
            await DisplayAlertAsync("Error", "Please enter email and password", "OK");
            return;
        }

        // Show loading
        var button = sender as Button;
        if (button != null)
        {
            button.IsEnabled = false;
            button.Text = "Signing in...";
        }

        // Attempt login
        var (success, message) = await AuthService.Instance.LoginUser(
            EmailEntry.Text.Trim(),
            PasswordEntry.Text);

        if (button != null)
        {
            button.IsEnabled = true;
            button.Text = "Sign in";
        }

        if (success)
        {
            // Load user's todos
            await TodoDataService.Instance.LoadUserTodos(AuthService.Instance.GetUserId());

            // Navigate to main app
            if (Application.Current?.Windows.Count > 0)
            {
                Application.Current.Windows[0].Page = new AppShell();
            }
        }
        else
        {
            await DisplayAlertAsync("Login Failed", message, "OK");
        }
    }

    private async void OnSignUpClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new SignUpPage());
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Clear entries
        EmailEntry.Text = string.Empty;
        PasswordEntry.Text = string.Empty;

        // Check if user is already logged in
        if (await AuthService.Instance.IsUserLoggedIn())
        {
            await TodoDataService.Instance.LoadUserTodos(AuthService.Instance.GetUserId());
            if (Application.Current?.Windows.Count > 0)
            {
                Application.Current.Windows[0].Page = new AppShell();
            }
        }
    }
}