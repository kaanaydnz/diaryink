using DiaryInk.Models;
using DiaryInk.Services;

namespace DiaryInk.Views;

public partial class AddEntryPage : ContentPage
{
    private readonly DatabaseService _databaseService = new();

    public AddEntryPage()
    {
        InitializeComponent();
        EntryDatePicker.Date = DateTime.Today;
    }

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        string title = TitleEntry.Text?.Trim() ?? string.Empty;
        string content = ContentEditor.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(title))
        {
            await DisplayAlertAsync("Missing Title", "Please enter a title for your entry.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            await DisplayAlertAsync("Missing Content", "Please write something before saving.", "OK");
            return;
        }

        try
        {
            DiaryEntry entry = new()
            {
                Title = title,
                Date = EntryDatePicker.Date ?? DateTime.Today,
                Content = content
            };

            await _databaseService.AddEntryAsync(entry);

            await DisplayAlertAsync("Success", "Your entry has been saved.", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", $"Could not save your entry: {ex.Message}", "OK");
        }
    }
}
