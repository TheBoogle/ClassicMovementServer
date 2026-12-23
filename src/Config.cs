using SPTarkov.Common.Models.Logging;
using SPTarkov.DI;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.Server.Core.Utils;
using System.Reflection;
using System.Text.Json.Serialization;

namespace ClassicMovementServer;

/// <summary>
/// Metadata for this mod.
/// </summary>
public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.boogle.classicmovement";
    public string Name { get; init; } = "ClassicMovement";
    public string Author { get; init; } = "Boogle";
    public List<string>? Contributors { get; init; }
    public SemanticVersioning.Version Version { get; init; } = new("2.0.0");
    public SemanticVersioning.Range SptVersion { get; init; } = new("~5.0.0");
    public bool HasPrepatcher { get; init; } = false;
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public string? Url { get; init; } = "https://sp-mod.com/mod/1860/classic-movement";
    public string License { get; init; } = "MIT";
}

/// <summary>
/// The settings that the client mod pulls from the server on startup.
/// </summary>
public class OldTarkovMovementConfig
{
    public bool NostalgiaMode { get; set; }
    public bool DoesAimingSlowYouDown { get; set; }
    public bool QuickTilting { get; set; }
    public bool NoInertia { get; set; }
    public bool BotsUseOldMovement { get; set; }
    public bool DoBushesSlowYouDown { get; set; }
    public bool RemoveJitteryRotation { get; set; }
}

/// <summary>
/// Loads the config file on startup and makes it available to the router.
/// </summary>
[Injectable(TypePriority = OnLoadOrder.Preload + 1)]
public class OldTarkovMovementLoader(
    ISptLogger<OldTarkovMovementLoader> Logger,
    JsonUtil jsonUtil,
    ModHelper ModHelper)
    : IOnLoad
{
    public static OldTarkovMovementConfig? LoadedConfig;

    private const string DefaultConfig = """
        {
        	// Actually enables the inertia-less movement, setting to false will mean you have inertia
        	"NoInertia": true,

        	// Having this on will make leaning much faster like it used to be
        	"QuickTilting": true,

        	// Do bushes slow you down when running through them or not
        	"DoBushesSlowYouDown": false,

        	// Determines if AI bots will use the old (mod) movement or not, turning this off will make them less insane.
        	"BotsUseOldMovement": true,

        	// Does aiming reduce movement speed
        	"DoesAimingSlowYouDown": true,

        	// Makes looking around much smoother, removes the "jittering" or "fidgeting", designed for new players and dads
        	// This setting may cause issues, it's not been tested much.
        	"RemoveJitteryRotation": false
        }
        """;

    public Task OnLoadAsync(CancellationToken cancellationToken = default)
    {
        var PathToMod = ModHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());

        var ConfigFolder = Path.Combine(PathToMod, "Config");

        if (!Directory.Exists(ConfigFolder))
        {
            Directory.CreateDirectory(ConfigFolder);
        }

        var ConfigPath = Path.Combine(ConfigFolder, "settings.jsonc");

        if (!File.Exists(ConfigPath))
        {
            File.WriteAllText(ConfigPath, DefaultConfig);
            Logger.Info($"Created default Classic Movement config at: {ConfigPath}");
        }

        var ConfigData = ModHelper.GetRawFileData(ConfigFolder, "settings.jsonc");

        LoadedConfig = jsonUtil.Deserialize<OldTarkovMovementConfig>(ConfigData);

        if (LoadedConfig is null)
        {
            Logger.Error($"Failed to read the Classic Movement config at: {ConfigPath}, using defaults");

            LoadedConfig = jsonUtil.Deserialize<OldTarkovMovementConfig>(DefaultConfig)
                ?? new OldTarkovMovementConfig();
        }

        Logger.Success($"Loaded Classic Movement config from: {ConfigPath}");

        return Task.CompletedTask;
    }
}

/// <summary>
/// Adds a route for fetching the loaded config.
/// </summary>
[Injectable]
public class OldTarkovMovementRouter(JsonUtil JsonUtil)
    : StaticRouter(JsonUtil, GetCustomRoutes(JsonUtil))
{
    private static List<RouteAction> GetCustomRoutes(JsonUtil JsonUtil)
    {
        return
        [
            new RouteAction(
                "/ClassicMovement/GetConfig",
                (url, info, sessionId, output, cancellationToken) =>
                    HandleRoute(JsonUtil)
            )
        ];
    }

    private static ValueTask<object> HandleRoute(JsonUtil jsonUtil)
    {
        if (OldTarkovMovementLoader.LoadedConfig is null)
        {
            return new ValueTask<object>("Config not loaded");
        }

        var Json = jsonUtil.Serialize(OldTarkovMovementLoader.LoadedConfig) ?? "Config not loaded";
        return new ValueTask<object>(Json);
    }
}
