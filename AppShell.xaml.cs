using JabonApp.Pages;

namespace JabonApp;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		Routing.RegisterRoute(nameof(RecipeDetailPage), typeof(RecipeDetailPage));
		Routing.RegisterRoute(nameof(RecipeEditPage), typeof(RecipeEditPage));
	}
}
