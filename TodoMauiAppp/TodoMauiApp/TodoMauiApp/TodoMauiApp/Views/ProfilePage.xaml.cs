using TodoMauiApp.Services;

namespace TodoMauiApp.Views;

public partial class ProfilePage : ContentPage
{
    public ProfilePage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Update user info
        UserNameLabel.Text = $"Welcome, {AuthService.Instance.GetUserName()}!";
        UserEmailLabel.Text = AuthService.Instance.GetUserEmail();
    }

    private async void OnSignOutClicked(object? sender, EventArgs e)
    {
        bool confirm = await DisplayAlertAsync("Sign Out", "Are you sure you want to sign out?", "Yes", "No");

        if (confirm)
        {
            await AuthService.Instance.LogoutUser();
            if (Application.Current?.Windows.Count > 0)
            {
                Application.Current.Windows[0].Page = new NavigationPage(new SignInPage());
            }
        }
    }
}