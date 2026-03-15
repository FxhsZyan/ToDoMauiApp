using TodoMauiApp.Models;
using TodoMauiApp.Services;

namespace TodoMauiApp.Views;

public partial class EditCompletedPage : ContentPage
{
    private ToDoClass _item;

    public EditCompletedPage(ToDoClass item)
    {
        InitializeComponent();
        _item = item;

        TitleEntry.Text = item.item_name;
        DetailsEditor.Text = item.item_description;
    }

    private async void OnUpdateClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleEntry.Text))
        {
            await DisplayAlertAsync("Error", "Please enter a title", "OK");
            return;
        }

        // Update the item
        _item.item_name = TitleEntry.Text;
        _item.item_description = DetailsEditor.Text ?? "";

        // Force save
        TodoDataService.Instance.UpdateTodo(_item);

        // Force UI refresh by triggering property change
        var index = TodoDataService.Instance.CompletedItems.IndexOf(_item);
        if (index >= 0)
        {
            TodoDataService.Instance.CompletedItems.RemoveAt(index);
            TodoDataService.Instance.CompletedItems.Insert(index, _item);
        }

        await DisplayAlertAsync("Success", "Todo updated!", "OK");
        await Navigation.PopAsync();
    }

    private async void OnIncompleteClicked(object? sender, EventArgs e)
    {
        TodoDataService.Instance.IncompleteTodo(_item);
        await DisplayAlertAsync("Success", "Moved to pending!", "OK");
        await Navigation.PopAsync();
    }

    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        bool confirm = await DisplayAlertAsync("Delete", $"Delete '{_item.item_name}'?", "Yes", "No");
        if (confirm)
        {
            TodoDataService.Instance.DeleteTodo(_item);
            await Navigation.PopAsync();
        }
    }

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}