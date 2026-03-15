using TodoMauiApp.Services;
using TodoMauiApp.Models;

namespace TodoMauiApp.Views;

public partial class TodoPage : ContentPage
{
    public TodoPage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    public System.Collections.ObjectModel.ObservableCollection<ToDoClass> TodoItems
        => TodoDataService.Instance.TodoItems;

    private async void OnAddClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddTodoPage());
    }

    private async void OnItemTapped(object? sender, EventArgs e)
    {
        var label = sender as Label;
        var item = label?.BindingContext as ToDoClass;

        if (item != null)
        {
            await Navigation.PushAsync(new EditTodoPage(item));
        }
    }

    private async void OnEditClicked(object? sender, EventArgs e)
    {
        var button = sender as Button;
        var item = button?.CommandParameter as ToDoClass;

        if (item != null)
        {
            await Navigation.PushAsync(new EditTodoPage(item));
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

    private async void OnCompleteClicked(object? sender, EventArgs e)
    {
        var button = sender as Button;
        var item = button?.CommandParameter as ToDoClass;

        if (item != null)
        {
            TodoDataService.Instance.CompleteTodo(item);
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        OnPropertyChanged(nameof(TodoItems));
    }
}
