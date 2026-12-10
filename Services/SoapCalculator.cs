using System.Globalization;

namespace JabonApp.Services;

public enum AromaType
{
    Fragancia,
    AceiteEsencial
}

public enum AromaIntensity
{
    Suave,
    Medio,
    Fuerte
}

/// <summary>Ingrediente que se mezcla en la base (exfoliante, botánico, polvo...).</summary>
public sealed record Additive(
    string Key,
    string Name,
    string Emoji,
    string TileHex,
    double Percent,          // % recomendado sobre el peso de la base
    double MaxPercent,       // % máximo antes de que la barra se vea o se sienta mal
    double GramsPerTeaspoon, // para convertir gramos a cucharaditas
    string SuggestedAroma,
    AromaType SuggestedType,
    string Tip)
{
    public string Display => $"{Emoji} {Name}";
}

public sealed record CalcResult(
    double BaseGrams,
    Additive Additive,
    double AdditiveGrams,
    double AdditiveMaxGrams,
    double AdditiveTeaspoons,
    double AromaGrams,
    int AromaDrops,
    double AromaPercent);

public static class SoapCalculator
{
    /// <summary>Un gramo de aroma son ~1.1 ml y un ml son ~20 gotas.</summary>
    public const double DropsPerGram = 22;

    public static readonly IReadOnlyList<Additive> Additives = new List<Additive>
    {
        new("cafe", "Café molido", "☕", "#8B5E3C", 1.5, 3, 2.5, "Moca", AromaType.Fragancia,
            "Usa café molido fino y seco. El grueso raspa demasiado."),
        new("avena", "Avena molida", "🌾", "#D9B77E", 2, 4, 2.2, "Miel y almendra", AromaType.Fragancia,
            "Muélela bien fina; la avena entera se va al fondo del molde."),
        new("manzanilla", "Manzanilla seca", "🌼", "#E8C547", 1, 2, 0.8, "Lavanda", AromaType.AceiteEsencial,
            "Tritúrala o úsala en polvo para que no se oscurezca en la superficie."),
        new("aloe", "Aloe vera en polvo", "🌿", "#7FB77E", 1, 2, 3, "Pepino y té verde", AromaType.Fragancia,
            "Mézclalo primero con un poco de base derretida para evitar grumos."),
        new("pepino", "Pepino en polvo", "🥒", "#A8C98A", 2, 5, 2.5, "Pepino y melón", AromaType.Fragancia,
            "Da un tono verde suave; combina bien con aloe."),
        new("fenogreco", "Fenogreco molido", "🫘", "#B8864B", 1, 2, 3, "Vainilla", AromaType.Fragancia,
            "Tiene olor propio fuerte; la vainilla o el maple lo suavizan."),
    };

    public static Additive Find(string? key) =>
        Additives.FirstOrDefault(a => a.Key == key) ?? Additives[0];

    /// <summary>% del peso de la base que se destina al aroma.</summary>
    public static double AromaPercent(AromaType type, AromaIntensity intensity) =>
        type == AromaType.AceiteEsencial
            ? intensity switch { AromaIntensity.Suave => 0.3, AromaIntensity.Medio => 0.6, _ => 1.0 }
            : intensity switch { AromaIntensity.Suave => 0.5, AromaIntensity.Medio => 1.0, _ => 2.0 };

    public static CalcResult Calculate(double baseGrams, Additive additive, AromaType type, AromaIntensity intensity)
    {
        if (baseGrams < 0 || double.IsNaN(baseGrams) || double.IsInfinity(baseGrams))
            baseGrams = 0;

        var additiveGrams = baseGrams * additive.Percent / 100.0;
        var additiveMax = baseGrams * additive.MaxPercent / 100.0;
        var teaspoons = additiveGrams / additive.GramsPerTeaspoon;

        var aromaPercent = AromaPercent(type, intensity);
        var aromaGrams = baseGrams * aromaPercent / 100.0;
        var drops = (int)Math.Round(aromaGrams * DropsPerGram);

        return new CalcResult(baseGrams, additive, additiveGrams, additiveMax, teaspoons, aromaGrams, drops, aromaPercent);
    }

    public static string FormatGrams(double grams)
    {
        var format = grams < 10 ? "0.0" : "0";
        return grams.ToString(format, CultureInfo.CurrentCulture) + " g";
    }

    public static string FormatTeaspoons(double teaspoons)
    {
        var quarters = Math.Round(teaspoons * 4) / 4;
        if (quarters <= 0)
            return "una pizca";

        var whole = (int)Math.Floor(quarters);
        var fraction = quarters - whole;
        var fractionText = fraction switch
        {
            0.25 => "¼",
            0.5 => "½",
            0.75 => "¾",
            _ => ""
        };

        var number = (whole > 0 ? whole.ToString(CultureInfo.InvariantCulture) : "") + fractionText;
        return $"{number} {(quarters <= 1 ? "cdta" : "cdtas")}";
    }

    public static string FormatDrops(int drops) => drops == 1 ? "1 gota" : $"{drops} gotas";

    public static bool TryParseNumber(string? text, out double value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(text))
            return false;
        return double.TryParse(text.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }
}
