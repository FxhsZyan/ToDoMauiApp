using TodoMauiApp.Services;
using TodoMauiApp.Models;

namespace TodoMauiApp.Views;

public partial class CompletedPage : ContentPage
{
    public CompletedPage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    public System.Collections.ObjectModel.ObservableCollection<ToDoClass> CompletedItems
        => TodoDataService.Instance.CompletedItems;

    private async void OnItemTapped(object? sender, EventArgs e)
    {
        var label = sender as Label;
        var item = label?.BindingContext as ToDoClass;

        if (item != null)
        {
            await Navigation.PushAsync(new EditCompletedPage(item));
        }
    }

    private async void OnEditClicked(object? sender, EventArgs e)
    {
        var button = sender as Button;
        var item = button?.CommandParameter as ToDoClass;

        if (item != null)
        {
            await Navigation.PushAsync(new EditCompletedPage(item));
        }
    }

    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        var button = sender as Button;
        var item = button?.CommandParameter as ToDoClass;

        if (item != null)
        {
            bool confirm = await DisplayAlertAsync("Delete", $"Delete '{item.item_name}'?", "Yes", "No");
            if (confirm)
            {
                TodoDataService.Instance.DeleteTodo(item);
            }
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        OnPropertyChanged(nameof(CompletedItems));
    }
}