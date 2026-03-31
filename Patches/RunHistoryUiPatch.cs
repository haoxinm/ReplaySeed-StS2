using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Screens.RunHistoryScreen;
using MegaCrit.Sts2.Core.Runs;

namespace ReplaySeed.Patches;

/// <summary>
/// Patches NRunHistory.DisplayRun to add a Replay button that starts a new run
/// with the same seed, character, and ascension as the displayed historical run.
/// </summary>
static class RunHistoryUiPatch
{
    private const string ReplayButtonName = "ReplaySeedButton";

    // Updated each time DisplayRun fires — safe because NRunHistory is single-instance.
    private static RunHistory? _currentHistory;

    public static void TryPatch(Harmony harmony)
    {
        var method = AccessTools.Method(typeof(NRunHistory), "DisplayRun");
        if (method == null)
        {
            MainFile.Logger.Warn("Could not find NRunHistory.DisplayRun. Replay button will be unavailable.");
            return;
        }

        try
        {
            harmony.Patch(method, postfix: new HarmonyMethod(AccessTools.Method(typeof(RunHistoryUiPatch), nameof(Postfix))));
            MainFile.Logger.Info("Successfully patched NRunHistory.DisplayRun.");
        }
        catch (Exception ex)
        {
            MainFile.Logger.Error($"Failed to patch NRunHistory.DisplayRun: {ex.Message}");
        }
    }

    static void Postfix(NRunHistory __instance, RunHistory history)
    {
        try
        {
            _currentHistory = history;
            var inst = __instance;
            Callable.From(() => UpdateReplayButton(inst)).CallDeferred();
        }
        catch (Exception ex)
        {
            MainFile.Logger.Error($"Error in RunHistoryUiPatch.Postfix: {ex.Message}");
        }
    }

    private static void UpdateReplayButton(NRunHistory instance)
    {
        try
        {
            if (!GodotObject.IsInstanceValid(instance)) return;

            var history = _currentHistory;
            if (history == null) return;

            // Skip runs with no seed (e.g. daily runs or corrupted entries)
            if (string.IsNullOrEmpty(history.Seed)) return;
            if (history.Players == null || history.Players.Count == 0) return;

            // Find existing button or create it
            Button? btn = null;
            foreach (var child in instance.GetChildren())
            {
                if (child.Name.ToString() == ReplayButtonName)
                {
                    btn = child as Button;
                    break;
                }
            }

            if (btn == null)
            {
                btn = new Button();
                btn.Name = ReplayButtonName;
                btn.Text = "Replay";

                // Anchor to bottom-center of the NRunHistory control
                btn.AnchorLeft = 0.5f;
                btn.AnchorRight = 0.5f;
                btn.AnchorTop = 1.0f;
                btn.AnchorBottom = 1.0f;
                btn.OffsetLeft = -80f;
                btn.OffsetRight = 80f;
                btn.OffsetTop = -70f;
                btn.OffsetBottom = -10f;

                // Red background with orange/yellow text
                var styleNormal = new StyleBoxFlat();
                styleNormal.BgColor = new Color(0.75f, 0.10f, 0.05f); // deep red
                styleNormal.CornerRadiusTopLeft = 4;
                styleNormal.CornerRadiusTopRight = 4;
                styleNormal.CornerRadiusBottomLeft = 4;
                styleNormal.CornerRadiusBottomRight = 4;

                var styleHover = new StyleBoxFlat();
                styleHover.BgColor = new Color(0.95f, 0.25f, 0.05f); // brighter red on hover
                styleHover.CornerRadiusTopLeft = 4;
                styleHover.CornerRadiusTopRight = 4;
                styleHover.CornerRadiusBottomLeft = 4;
                styleHover.CornerRadiusBottomRight = 4;

                var stylePressed = new StyleBoxFlat();
                stylePressed.BgColor = new Color(0.55f, 0.07f, 0.03f); // darker red when pressed
                stylePressed.CornerRadiusTopLeft = 4;
                stylePressed.CornerRadiusTopRight = 4;
                stylePressed.CornerRadiusBottomLeft = 4;
                stylePressed.CornerRadiusBottomRight = 4;

                btn.AddThemeStyleboxOverride("normal", styleNormal);
                btn.AddThemeStyleboxOverride("hover", styleHover);
                btn.AddThemeStyleboxOverride("pressed", stylePressed);
                btn.AddThemeColorOverride("font_color", new Color(1.0f, 0.85f, 0.20f));         // golden yellow
                btn.AddThemeColorOverride("font_hover_color", new Color(1.0f, 0.95f, 0.40f));   // brighter on hover
                btn.AddThemeColorOverride("font_pressed_color", new Color(1.0f, 0.75f, 0.10f)); // slightly dimmer on press

                instance.AddChild(btn);
                btn.Pressed += OnReplayPressed;
                MainFile.Logger.Info("Replay button added to NRunHistory.");
            }

            // Always update tooltip with current run details
            btn.TooltipText = $"Replay: {history.Seed} | {history.Players[0].Character.Entry} | A{history.Ascension}";
        }
        catch (Exception ex)
        {
            MainFile.Logger.Error($"Error in RunHistoryUiPatch.UpdateReplayButton: {ex.Message}");
        }
    }

    private static void OnReplayPressed()
    {
        try
        {
            var history = _currentHistory;
            if (history == null) return;
            RunStarter.StartSeededRun(history);
        }
        catch (Exception ex)
        {
            MainFile.Logger.Error($"Error in RunHistoryUiPatch.OnReplayPressed: {ex.Message}");
        }
    }
}
