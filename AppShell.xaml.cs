namespace DiaryInk;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		Application.Current!.UserAppTheme = AppTheme.Light;

		Routing.RegisterRoute("add-entry", typeof(Views.AddEntryPage));
		Routing.RegisterRoute("edit-entry", typeof(Views.EditEntryPage));
	}
}
