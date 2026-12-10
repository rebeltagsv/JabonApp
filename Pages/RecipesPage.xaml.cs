using JabonApp.Models;
using JabonApp.Services;

namespace JabonApp.Pages;

public partial class RecipesPage : ContentPage
{
	public RecipesPage()
	{
		InitializeComponent();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();

		var recipes = RecipeStore.GetAll();
		RecipeList.ItemsSource = recipes;
		CountLabel.Text = recipes.Count == 1 ? "1 receta guardada" : $"{recipes.Count} recetas guardadas";
	}

	private async void OnRecipeTapped(object? sender, TappedEventArgs e)
	{
		if (sender is BindableObject { BindingContext: Recipe recipe })
			await Shell.Current.GoToAsync($"{nameof(RecipeDetailPage)}?id={recipe.Id}");
	}

	private async void OnNewRecipeClicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync(nameof(RecipeEditPage));
	}
}
