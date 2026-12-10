using JabonApp.Services;

namespace JabonApp.Pages;

public partial class CalculatorPage : ContentPage
{
	public static readonly string[] AromaTypeNames = { "Fragancia / aroma", "Aceite esencial" };
	public static readonly string[] IntensityNames = { "Suave", "Medio", "Fuerte" };

	bool _ready;

	public CalculatorPage()
	{
		InitializeComponent();

		AdditivePicker.ItemsSource = SoapCalculator.Additives.Select(a => a.Display).ToList();
		TypePicker.ItemsSource = AromaTypeNames;
		IntensityPicker.ItemsSource = IntensityNames;

		IntensityPicker.SelectedIndex = (int)AromaIntensity.Medio;
		TypePicker.SelectedIndex = (int)SoapCalculator.Additives[0].SuggestedType;
		_ready = true;
		AdditivePicker.SelectedIndex = 0; // dispara OnAdditiveChanged
	}

	Additive CurrentAdditive =>
		AdditivePicker.SelectedIndex >= 0
			? SoapCalculator.Additives[AdditivePicker.SelectedIndex]
			: SoapCalculator.Additives[0];

	private void OnAdditiveChanged(object? sender, EventArgs e)
	{
		if (!_ready || AdditivePicker.SelectedIndex < 0)
			return;

		// Al cambiar de ingrediente se propone el tipo de aroma que mejor le va.
		TypePicker.SelectedIndex = (int)CurrentAdditive.SuggestedType;
		Recalculate();
	}

	private void OnInputChanged(object? sender, EventArgs e) => Recalculate();

	private void OnQuickAmount(object? sender, EventArgs e)
	{
		if (sender is Button { CommandParameter: string amount })
			BaseEntry.Text = amount;
	}

	void Recalculate()
	{
		if (!_ready || TypePicker.SelectedIndex < 0 || IntensityPicker.SelectedIndex < 0)
			return;

		var additive = CurrentAdditive;
		var type = (AromaType)TypePicker.SelectedIndex;
		var intensity = (AromaIntensity)IntensityPicker.SelectedIndex;

		if (!SoapCalculator.TryParseNumber(BaseEntry.Text, out var grams) || grams <= 0)
			grams = 0;

		var r = SoapCalculator.Calculate(grams, additive, type, intensity);

		var aromaKind = type == AromaType.AceiteEsencial ? "aceite esencial" : "aroma";
		DropsLabel.Text = SoapCalculator.FormatDrops(r.AromaDrops);
		AromaDetail.Text = $"de {aromaKind} de {additive.SuggestedAroma} · {SoapCalculator.FormatGrams(r.AromaGrams)} ({r.AromaPercent:0.#}% de la base)";

		AdditiveTitle.Text = additive.Name.ToUpperInvariant();
		AdditiveLabel.Text = SoapCalculator.FormatGrams(r.AdditiveGrams);
		AdditiveDetail.Text = $"≈ {SoapCalculator.FormatTeaspoons(r.AdditiveTeaspoons)} · máximo {SoapCalculator.FormatGrams(r.AdditiveMaxGrams)}";

		TipLabel.Text = additive.Tip;
		SuggestionLabel.Text = $"Aroma que combina: {additive.SuggestedAroma}. Con la base en la mano, mide el aroma gota a gota y agrégalo al final, cuando la mezcla ya bajó de ~55 °C.";
	}
}
