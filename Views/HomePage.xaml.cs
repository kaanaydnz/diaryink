
using DiaryInk.Services;
using DiaryInk.Models;

namespace DiaryInk.Views;

public partial class HomePage : ContentPage
{
	private readonly DatabaseService _databaseService = new();
	private List<DiaryEntry> _allEntries = new();
	private void OnSortChanged(object? sender, EventArgs e)
	{
		ApplySearch();
	}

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
			_allEntries = await _databaseService.GetEntriesAsync();

			ApplySearch();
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

	private void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
	{
		ApplySearch();
	}

	private void ApplySearch()
	{
		string searchText = SearchEntry.Text?.Trim() ?? string.Empty;

		var filteredEntries = _allEntries
			.Where(entry =>
				entry.Title.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
				entry.Content.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
				entry.Date.ToString("MMMM dd, yyyy", System.Globalization.CultureInfo.GetCultureInfo("en-US"))
					.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
				entry.Date.ToString("dd.MM.yyyy")
					.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
				entry.Date.ToString("yyyy")
					.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
				entry.Date.ToString("dd")
					.Contains(searchText, StringComparison.OrdinalIgnoreCase))
			.ToList();

		if (SortPicker.SelectedIndex == 1)
		{
			filteredEntries = filteredEntries
				.OrderBy(entry => entry.Date)
				.ToList();
		}
		else
		{
			filteredEntries = filteredEntries
				.OrderByDescending(entry => entry.Date)
				.ToList();
		}

		EmptyState.IsVisible = _allEntries.Count == 0;

		NoResultsState.IsVisible =
			_allEntries.Count > 0 && filteredEntries.Count == 0;

		BindableLayout.SetItemsSource(EntriesList, filteredEntries);
	}
}
