using System.Text.Json.Serialization;
using JabonApp.Services;

namespace JabonApp.Models;

public class Recipe
{
    public const string DefaultSteps =
        "1. Corta la base en cubos y pésala.\n" +
        "2. Derrítela en el microondas en intervalos de 20-30 s, sin dejar que hierva.\n" +
        "3. Deja enfriar hasta ~55 °C. Mezcla el ingrediente seco con un poco de base derretida para evitar grumos.\n" +
        "4. Integra todo, agrega colorante si usas y al final el aroma. Mezcla suave para no hacer burbujas.\n" +
        "5. Vierte en el molde y rocía alcohol isopropílico para quitar las burbujas.\n" +
        "6. Deja endurecer 2-4 horas (o 1 hora en refrigerador) y desmolda.";

    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string Emoji { get; set; } = "🧼";
    public string AdditiveKey { get; set; } = "cafe";
    public string AromaName { get; set; } = "";
    public AromaType AromaType { get; set; } = AromaType.Fragancia;
    public AromaIntensity Intensity { get; set; } = AromaIntensity.Medio;
    public double BaseGrams { get; set; } = 100;
    public string Colorant { get; set; } = "";
    public string Steps { get; set; } = DefaultSteps;

    [JsonIgnore] public Additive Additive => SoapCalculator.Find(AdditiveKey);

    [JsonIgnore]
    public string Subtitle =>
        string.IsNullOrWhiteSpace(AromaName)
            ? Additive.Name
            : $"{Additive.Name} · aroma {AromaName}";

    [JsonIgnore] public Color TileColor => Color.FromArgb(Additive.TileHex).WithAlpha(0.28f);

    public CalcResult Calculate(double? baseGrams = null) =>
        SoapCalculator.Calculate(baseGrams ?? BaseGrams, Additive, AromaType, Intensity);
}
