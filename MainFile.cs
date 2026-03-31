using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;
using ReplaySeed.Patches;

namespace ReplaySeed;

[ModInitializer(nameof(Initialize))]
public partial class MainFile : Godot.Node
{
    public const string ModId = "ReplaySeed";

    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } = new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

    public static void Initialize()
    {
        Harmony harmony = new(ModId);

        // All patches applied manually — no PatchAll()
        RunHistoryUiPatch.TryPatch(harmony);

        Logger.Info("ReplaySeed initialized.");
    }
}
