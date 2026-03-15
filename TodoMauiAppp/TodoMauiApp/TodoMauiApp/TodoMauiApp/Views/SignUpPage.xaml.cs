using TodoMauiApp.Services;

namespace TodoMauiApp.Views;

public partial class SignUpPage : ContentPage
{
    public SignUpPage()
    {
        InitializeComponent();
    }

    private async void OnSignUpClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(UserNameEntry.Text) ||
            string.IsNullOrWhiteSpace(EmailEntry.Text) ||
            string.IsNullOrWhiteSpace(PasswordEntry.Text))
        {
            await DisplayAlertAsync("Error", "Please fill all fields", "OK");
            return;
        }

        if (PasswordEntry.Text != ConfirmPasswordEntry.Text)
        {
            await DisplayAlertAsync("Error", "Passwords do not match", "OK");
            return;
        }

        // Show loading
        var button = sender as Button;
        if (button != null)
        {
            button.IsEnabled = false;
            button.Text = "Creating account...";
        }

        // Attempt registration
        var (success, message) = await AuthService.Instance.RegisterUser(
            UserNameEntry.Text.Trim(),
            EmailEntry.Text.Trim(),
            PasswordEntry.Text);

        if (button != null)
        {
            button.IsEnabled = true;
            button.Text = "Sign up";
        }

        if (success)
        {
            await DisplayAlertAsync("Success", message, "OK");
            await Navigation.PopAsync();
        }
        else
        {
            await DisplayAlertAsync("Registration Failed", message, "OK");
        }
    }

    private async void OnSignInClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}