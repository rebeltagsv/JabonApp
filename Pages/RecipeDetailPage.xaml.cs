using JabonApp.Models;
using JabonApp.Services;

namespace JabonApp.Pages;

[QueryProperty(nameof(RecipeId), "id")]
public partial class RecipeDetailPage : ContentPage
{
	Recipe? _recipe;

	public string? RecipeId { get; set; }

	public RecipeDetailPage()
	{
		InitializeComponent();
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();

		_recipe = RecipeStore.Get(RecipeId);
		if (_recipe == null)
		{
			await Shell.Current.GoToAsync("..");
			return;
		}

		Title = _recipe.Name;
		EmojiLabel.Text = _recipe.Emoji;
		NameLabel.Text = _recipe.Name;
		DescriptionLabel.Text = _recipe.Description;
		DescriptionLabel.IsVisible = !string.IsNullOrWhiteSpace(_recipe.Description);
		StepsLabel.Text = _recipe.Steps;

		ColorantRow.IsVisible = !string.IsNullOrWhiteSpace(_recipe.Colorant);
		ColorantLabel.Text = _recipe.Colorant;

		BaseEntry.Text = _recipe.BaseGrams.ToString("0.##");
		Recalculate();
	}

	void Recalculate()
	{
		if (_recipe == null)
			return;

		if (!SoapCalculator.TryParseNumber(BaseEntry.Text, out var grams) || grams <= 0)
			grams = 0;

		var result = _recipe.Calculate(grams);
		var additive = result.Additive;

		BaseValue.Text = SoapCalculator.FormatGrams(result.BaseGrams);

		AdditiveName.Text = $"{additive.Emoji} {additive.Name}";
		AdditiveValue.Text = SoapCalculator.FormatGrams(result.AdditiveGrams);
		AdditiveSub.Text = $"≈ {SoapCalculator.FormatTeaspoons(result.AdditiveTeaspoons)}";

		var aromaKind = _recipe.AromaType == AromaType.AceiteEsencial ? "Aceite esencial" : "Aroma";
		AromaName.Text = string.IsNullOrWhiteSpace(_recipe.AromaName) ? aromaKind : $"{aromaKind} de {_recipe.AromaName}";
		AromaValue.Text = SoapCalculator.FormatDrops(result.AromaDrops);
		AromaSub.Text = $"{SoapCalculator.FormatGrams(result.AromaGrams)} · {result.AromaPercent:0.#}% de la base";
	}

	private void OnBaseChanged(object? sender, TextChangedEventArgs e) => Recalculate();

	private void OnQuickAmount(object? sender, EventArgs e)
	{
		if (sender is Button { CommandParameter: string amount })
			BaseEntry.Text = amount;
	}

	private async void OnEditClicked(object? sender, EventArgs e)
	{
		if (_recipe != null)
			await Shell.Current.GoToAsync($"{nameof(RecipeEditPage)}?id={_recipe.Id}");
	}

	private async void OnDeleteClicked(object? sender, EventArgs e)
	{
		if (_recipe == null)
			return;

		var confirm = await DisplayAlertAsync("Eliminar receta", $"¿Seguro que quieres eliminar «{_recipe.Name}»?", "Eliminar", "Cancelar");
		if (!confirm)
			return;

		RecipeStore.Delete(_recipe.Id);
		await Shell.Current.GoToAsync("..");
	}
}
