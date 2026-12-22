using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Common;
using Path = System.IO.Path;

namespace MakeMedsGreatAgain;

/// <summary>
/// Loads config.jsonc once and shares it between the loaders.
/// </summary>
[Injectable(InjectionType.Singleton)]
public class ModConfigLoader(ISptLogger<ModConfigLoader> logger, ModHelper modHelper)
{
    private const string FileName = "config.jsonc";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        // Fields missing from the file keep the defaults below.
        PreferredObjectCreationHandling = JsonObjectCreationHandling.Populate,
    };

    private static readonly JsonSerializerOptions StrictJsonOptions = new(JsonOptions)
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
    };

    private ModConfig? _config;
    private bool _loaded;

    /// <summary>
    /// The parsed config, or null if the file is missing or invalid.
    /// </summary>
    public ModConfig? Config
    {
        get
        {
            if (!_loaded)
            {
                _config = Load();
                _loaded = true;
            }

            return _config;
        }
    }

    private ModConfig? Load()
    {
        var path = Path.Combine(modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly()), FileName);

        try
        {
            var json = File.ReadAllText(path);
            var config = JsonSerializer.Deserialize<ModConfig>(json, JsonOptions);
            WarnUnknownField(json);
            return config;
        }
        catch (Exception ex)
        {
            logger.Error($"[MakeMedsGreatAgain] Failed to load {path}: {ex.Message}");
            return null;
        }
    }

    private void WarnUnknownField(string json)
    {
        try
        {
            JsonSerializer.Deserialize<ModConfig>(json, StrictJsonOptions);
        }
        catch (JsonException ex)
        {
            logger.Warning($"[MakeMedsGreatAgain] {FileName}: unknown field {ex.Path} (line {ex.LineNumber + 1}), ignored.");
        }
    }
}

public class ModConfig
{
    public bool Debug { get; set; }
    public ParacetamolConfig Paracetamol { get; } = new();
    public UsesConfig Uses { get; } = new();
    public LimbMaxHpConfig LimbMaxHp { get; } = new();
    public MedKitsConfig MedKits { get; } = new();
}

public class ParacetamolConfig
{
    public double Price { get; set; } = 5532;
    public double LootMultiplier { get; set; } = 0.5;
}

public class UsesConfig
{
    public int CalocB { get; set; } = 5;
    public int ArmyBandage { get; set; } = 4;
    public int Analgin { get; set; } = 10;
    public int Augmentin { get; set; } = 15;
    public int Ibuprofen { get; set; } = 20;
    public int Vaseline { get; set; } = 10;
    public int GoldenStar { get; set; } = 15;
    public int AluminumSplint { get; set; } = 10;
    public int Cms { get; set; } = 10;
    public int Surv12 { get; set; } = 15;

    public IEnumerable<(string Name, MongoId Id, int Uses)> All() =>
    [
        ("Caloc-B", MedIds.CalocB, CalocB),
        ("Army bandage", MedIds.ArmyBandage, ArmyBandage),
        ("Analgin", MedIds.Analgin, Analgin),
        ("Augmentin", MedIds.Augmentin, Augmentin),
        ("Ibuprofen", MedIds.Ibuprofen, Ibuprofen),
        ("Vaseline", MedIds.Vaseline, Vaseline),
        ("Golden Star", MedIds.GoldenStar, GoldenStar),
        ("Aluminum splint", MedIds.AluminumSplint, AluminumSplint),
        ("CMS", MedIds.Cms, Cms),
        ("Surv12", MedIds.Surv12, Surv12),
    ];
}

public class LimbMaxHpConfig
{
    public PercentRange Cms { get; } = new() { Min = 25, Max = 45 };
    public PercentRange Surv12 { get; } = new() { Min = 60, Max = 72 };
    public PercentRange MedKits { get; } = new() { Min = 25, Max = 45 };
}

public class PercentRange
{
    public int Min { get; set; }
    public int Max { get; set; }

    [JsonIgnore]
    public bool IsValid => Min >= 1 && Max <= 100 && Min <= Max;
}

public class MedKitsConfig
{
    public MedKit Grizzly { get; } = new()
    {
        Hp = 2250, HeavyBleeding = { Cost = 200 }, LightBleeding = { Cost = 100 }, Fracture = { Cost = 200 }, Surgery = { Cost = 550 },
    };

    public MedKit Ai2 { get; } = new()
    {
        Hp = 200, HeavyBleeding = { Cost = 100 }, LightBleeding = { Cost = 30 }, Fracture = { Cost = 100 }, Surgery = { Cost = 200 },
    };

    public MedKit CarKit { get; } = new()
    {
        Hp = 250, HeavyBleeding = { Cost = 100 }, LightBleeding = { Cost = 50 }, Fracture = { Cost = 100 }, Surgery = { Cost = 200 },
    };

    public MedKit Salewa { get; } = new()
    {
        Hp = 450, HeavyBleeding = { Cost = 175 }, LightBleeding = { Cost = 40 }, Fracture = { Cost = 100 }, Surgery = { Cost = 400 },
    };

    public MedKit Ifak { get; } = new()
    {
        Hp = 400, HeavyBleeding = { Cost = 175 }, LightBleeding = { Cost = 30 }, Fracture = { Cost = 180 }, Surgery = { Cost = 350 },
    };

    public MedKit Afak { get; } = new()
    {
        Hp = 420, HeavyBleeding = { Cost = 175 }, LightBleeding = { Cost = 30 }, Fracture = { Cost = 180 }, Surgery = { Cost = 370 },
    };

    public IEnumerable<(string Name, MongoId Id, MedKit Kit)> All() =>
    [
        ("Grizzly", MedIds.Grizzly, Grizzly),
        ("AI-2", MedIds.Ai2, Ai2),
        ("Car kit", MedIds.CarKit, CarKit),
        ("Salewa", MedIds.Salewa, Salewa),
        ("IFAK", MedIds.Ifak, Ifak),
        ("AFAK", MedIds.Afak, Afak),
    ];
}

public class MedKit
{
    public bool Enabled { get; set; } = true;
    public int Hp { get; set; }
    public Treatment HeavyBleeding { get; } = new();
    public Treatment LightBleeding { get; } = new();
    public Treatment Fracture { get; } = new();
    public Treatment Surgery { get; } = new();
}

public class Treatment
{
    public bool Enabled { get; set; } = true;
    public int Cost { get; set; }
}
