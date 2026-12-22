
using DiaryInk.Models;
using DiaryInk.Services;

namespace DiaryInk.Views;

public partial class EditEntryPage : ContentPage, IQueryAttributable
{
    private readonly DatabaseService _databaseService = new();
    private int _entryId;

    public EditEntryPage()
    {
        InitializeComponent();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("id", out object? value) &&
            int.TryParse(value?.ToString(), out int id))
        {
            _entryId = id;
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadEntryAsync();
    }

    private async Task LoadEntryAsync()
    {
        try
        {
            DiaryEntry? entry = await _databaseService.GetEntryByIdAsync(_entryId);

            if (entry == null)
            {
                await DisplayAlertAsync("Error", "Entry not found.", "OK");
                await Shell.Current.GoToAsync("..");
                return;
            }

            TitleEntry.Text = entry.Title;
            EntryDatePicker.Date = entry.Date;
            ContentEditor.Text = entry.Content;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", $"Could not load entry: {ex.Message}", "OK");
        }
    }

    private async void OnSaveChangesClicked(object? sender, EventArgs e)
    {
        string title = TitleEntry.Text?.Trim() ?? string.Empty;
        string content = ContentEditor.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(title))
        {
            await DisplayAlertAsync("Missing Title", "Please enter a title.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            await DisplayAlertAsync("Missing Content", "Please write something.", "OK");
            return;
        }

        try
        {
            DiaryEntry entry = new()
            {
                Id = _entryId,
                Title = title,
                Date = EntryDatePicker.Date ?? DateTime.Today,
                Content = content
            };

            await _databaseService.UpdateEntryAsync(entry);

            await DisplayAlertAsync("Success", "Your entry has been updated.", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", $"Could not update entry: {ex.Message}", "OK");
        }
    }

    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        bool confirm = await DisplayAlertAsync(
            "Delete Entry",
            "Are you sure you want to delete this entry?",
            "Delete",
            "Cancel");

        if (!confirm)
            return;

        try
        {
            DiaryEntry? entry = await _databaseService.GetEntryByIdAsync(_entryId);

            if (entry == null)
            {
                await DisplayAlertAsync("Error", "Entry not found.", "OK");
                await Shell.Current.GoToAsync("..");
                return;
            }

            await _databaseService.DeleteEntryAsync(entry);

            await DisplayAlertAsync("Success", "Your entry has been deleted.", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                $"Could not delete entry: {ex.Message}",
                "OK");
        }
    }
}
