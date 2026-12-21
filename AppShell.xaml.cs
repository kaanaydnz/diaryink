namespace DiaryInk;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		Routing.RegisterRoute("add-entry", typeof(Views.AddEntryPage));
	}
}
