using JabonApp.Models;
using JabonApp.Services;

namespace JabonApp.Pages;

[QueryProperty(nameof(RecipeId), "id")]
public partial class RecipeEditPage : ContentPage
{
	Recipe _recipe = new();
	bool _isNew = true;
	bool _loaded;

	public string? RecipeId { get; set; }

	public RecipeEditPage()
	{
		InitializeComponent();

		AdditivePicker.ItemsSource = SoapCalculator.Additives.Select(a => a.Display).ToList();
		TypePicker.ItemsSource = CalculatorPage.AromaTypeNames;
		IntensityPicker.ItemsSource = CalculatorPage.IntensityNames;
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();

		// Solo se carga una vez para no pisar lo que la persona ya escribió.
		if (_loaded)
			return;
		_loaded = true;

		var existing = RecipeStore.Get(RecipeId);
		if (existing != null)
		{
			_recipe = existing;
			_isNew = false;
			Title = "Editar receta";
		}

		NameEntry.Text = _recipe.Name;
		EmojiEntry.Text = _recipe.Emoji;
		DescriptionEntry.Text = _recipe.Description;
		AromaEntry.Text = _recipe.AromaName;
		BaseEntry.Text = _recipe.BaseGrams.ToString("0.##");
		ColorantEntry.Text = _recipe.Colorant;
		StepsEditor.Text = _recipe.Steps;

		var additiveIndex = SoapCalculator.Additives.ToList().FindIndex(a => a.Key == _recipe.AdditiveKey);
		AdditivePicker.SelectedIndex = Math.Max(additiveIndex, 0);
		TypePicker.SelectedIndex = (int)_recipe.AromaType;
		IntensityPicker.SelectedIndex = (int)_recipe.Intensity;
	}

	private void OnAdditiveChanged(object? sender, EventArgs e)
	{
		if (!_loaded || !_isNew || AdditivePicker.SelectedIndex < 0)
			return;

		// En recetas nuevas, sugiere el aroma y el tipo que mejor combinan con el ingrediente.
		var additive = SoapCalculator.Additives[AdditivePicker.SelectedIndex];
		if (string.IsNullOrWhiteSpace(AromaEntry.Text) || SoapCalculator.Additives.Any(a => a.SuggestedAroma == AromaEntry.Text))
			AromaEntry.Text = additive.SuggestedAroma;
		TypePicker.SelectedIndex = (int)additive.SuggestedType;
	}

	private async void OnSaveClicked(object? sender, EventArgs e)
	{
		var name = NameEntry.Text?.Trim() ?? "";
		if (name.Length == 0)
		{
			await DisplayAlertAsync("Falta el nombre", "Ponle un nombre a tu receta.", "OK");
			return;
		}

		if (!SoapCalculator.TryParseNumber(BaseEntry.Text, out var grams) || grams <= 0)
		{
			await DisplayAlertAsync("Base inválida", "Escribe la cantidad de base en gramos (por ejemplo 100).", "OK");
			return;
		}

		_recipe.Name = name;
		_recipe.Emoji = string.IsNullOrWhiteSpace(EmojiEntry.Text) ? "🧼" : EmojiEntry.Text.Trim();
		_recipe.Description = DescriptionEntry.Text?.Trim() ?? "";
		_recipe.AdditiveKey = SoapCalculator.Additives[Math.Max(AdditivePicker.SelectedIndex, 0)].Key;
		_recipe.AromaName = AromaEntry.Text?.Trim() ?? "";
		_recipe.AromaType = (AromaType)Math.Max(TypePicker.SelectedIndex, 0);
		_recipe.Intensity = IntensityPicker.SelectedIndex < 0 ? AromaIntensity.Medio : (AromaIntensity)IntensityPicker.SelectedIndex;
		_recipe.BaseGrams = grams;
		_recipe.Colorant = ColorantEntry.Text?.Trim() ?? "";
		_recipe.Steps = string.IsNullOrWhiteSpace(StepsEditor.Text) ? Recipe.DefaultSteps : StepsEditor.Text.Trim();

		RecipeStore.Save(_recipe);
		await Shell.Current.GoToAsync("..");
	}
}
