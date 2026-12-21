
namespace DiaryInk.Views;

public partial class HomePage : ContentPage
{
	public HomePage()
	{
		InitializeComponent();
	}

	private async void OnNewEntryClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("add-entry");
	}
}
