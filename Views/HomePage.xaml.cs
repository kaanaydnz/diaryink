
using DiaryInk.Services;

namespace DiaryInk.Views;

public partial class HomePage : ContentPage
{
	private readonly DatabaseService _databaseService = new();

	public HomePage()
	{
		InitializeComponent();
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();

		await LoadEntriesAsync();
	}

	private async Task LoadEntriesAsync()
	{
		try
		{
			var entries = await _databaseService.GetEntriesAsync();

			EmptyState.IsVisible = entries.Count == 0;

			BindableLayout.SetItemsSource(EntriesList, entries);
		}
		catch (Exception ex)
		{
			await DisplayAlertAsync(
				"Error",
				$"Could not load diary entries: {ex.Message}",
				"OK");
		}
	}

	private async void OnNewEntryClicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("add-entry");
	}

	private async void OnEditEntryClicked(object? sender, EventArgs e)
	{
		if (sender is Button button &&
			button.CommandParameter is int entryId)
		{
			await Shell.Current.GoToAsync($"edit-entry?id={entryId}");
		}
	}
}
