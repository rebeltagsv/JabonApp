using System.Text.Json;
using JabonApp.Models;
using JabonApp.Services;

namespace JabonApp.Services;

/// <summary>Guarda las recetas en un JSON dentro de la carpeta privada de la app.</summary>
public static class RecipeStore
{
    static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
    static string FilePath => Path.Combine(FileSystem.AppDataDirectory, "recipes.json");
    static List<Recipe>? _cache;

    public static IReadOnlyList<Recipe> GetAll() => Load().ToList();

    public static Recipe? Get(string? id) => Load().FirstOrDefault(r => r.Id == id);

    public static void Save(Recipe recipe)
    {
        var list = Load();
        var index = list.FindIndex(r => r.Id == recipe.Id);
        if (index >= 0)
            list[index] = recipe;
        else
            list.Insert(0, recipe);
        Persist(list);
    }

    public static void Delete(string id)
    {
        var list = Load();
        list.RemoveAll(r => r.Id == id);
        Persist(list);
    }

    static List<Recipe> Load()
    {
        if (_cache != null)
            return _cache;

        try
        {
            if (File.Exists(FilePath))
            {
                var json = File.ReadAllText(FilePath);
                _cache = JsonSerializer.Deserialize<List<Recipe>>(json, Options);
            }
        }
        catch
        {
            // Archivo dañado: se vuelve a las recetas de ejemplo.
            _cache = null;
        }

        if (_cache == null)
        {
            _cache = Seed();
            Persist(_cache);
        }
        return _cache;
    }

    static void Persist(List<Recipe> list)
    {
        _cache = list;
        try
        {
            File.WriteAllText(FilePath, JsonSerializer.Serialize(list, Options));
        }
        catch
        {
            // Si no se puede escribir, la app sigue funcionando con la memoria.
        }
    }

    static List<Recipe> Seed() => new()
    {
        new Recipe
        {
            Name = "Café y moca",
            Emoji = "☕",
            Description = "Exfoliante suave con aroma a moca para empezar el día.",
            AdditiveKey = "cafe",
            AromaName = "Moca",
            AromaType = AromaType.Fragancia,
            Colorant = "Colorante marrón (opcional)",
        },
        new Recipe
        {
            Name = "Avena y miel",
            Emoji = "🌾",
            Description = "Calmante y nutritiva, ideal para piel sensible.",
            AdditiveKey = "avena",
            AromaName = "Miel y almendra",
            AromaType = AromaType.Fragancia,
            Colorant = "Una pizca de colorante amarillo",
        },
        new Recipe
        {
            Name = "Manzanilla calmante",
            Emoji = "🌼",
            Description = "Flores secas y aroma floral suave.",
            AdditiveKey = "manzanilla",
            AromaName = "Lavanda",
            AromaType = AromaType.AceiteEsencial,
            Intensity = AromaIntensity.Medio,
        },
        new Recipe
        {
            Name = "Aloe y pepino",
            Emoji = "🥒",
            Description = "Frescura verde para piel que pide hidratación.",
            AdditiveKey = "aloe",
            AromaName = "Pepino y té verde",
            AromaType = AromaType.Fragancia,
            Colorant = "Colorante verde claro (opcional)",
        },
        new Recipe
        {
            Name = "Fenogreco y vainilla",
            Emoji = "🫘",
            Description = "Un toque dulce que suaviza el olor del fenogreco.",
            AdditiveKey = "fenogreco",
            AromaName = "Vainilla",
            AromaType = AromaType.Fragancia,
        },
    };
}
