using TodoMauiApp.Models;
using TodoMauiApp.Services;

namespace TodoMauiApp.Views;

public partial class AddTodoPage : ContentPage
{
    public AddTodoPage()
    {
        InitializeComponent();
    }

    private async void OnAddClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleEntry.Text))
        {
            await DisplayAlertAsync("Error", "Please enter a title", "OK");
            return;
        }

        var newItem = new ToDoClass
        {
            item_name = TitleEntry.Text,
            item_description = DetailsEditor.Text ?? "",
            status = "pending"
        };

        TodoDataService.Instance.AddTodo(newItem);
        await Navigation.PopAsync();
    }

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}