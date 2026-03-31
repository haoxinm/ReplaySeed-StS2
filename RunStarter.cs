using Godot;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Runs;

namespace ReplaySeed;

/// <summary>
/// Starts a new singleplayer run reusing the seed, character, and ascension from a RunHistory.
/// </summary>
static class RunStarter
{
    public static void StartSeededRun(RunHistory history)
    {
        var game = NGame.Instance;
        if (game == null)
        {
            MainFile.Logger.Error("NGame.Instance is null — cannot start run.");
            return;
        }

        // Warn if a run is currently in progress (run history is normally only
        // accessible from the main menu, so this guard fires in unusual cases).
        var runManager = RunManager.Instance;
        if (runManager?.IsInProgress == true)
        {
            ShowConfirmationDialog(game, history);
            return;
        }

        DoStartRun(game, history);
    }

    private static void ShowConfirmationDialog(NGame game, RunHistory history)
    {
        var dialog = new ConfirmationDialog();
        dialog.Title = "Abandon Current Run?";
        dialog.DialogText = "Starting a replay will abandon your current run. Continue?";
        dialog.Confirmed += () =>
        {
            dialog.QueueFree();
            DoStartRun(game, history);
        };
        dialog.Canceled += () => dialog.QueueFree();
        game.AddChild(dialog);
        dialog.PopupCentered();
    }

    private static void DoStartRun(NGame game, RunHistory history)
    {
        try
        {
            if (history.Players == null || history.Players.Count == 0)
            {
                MainFile.Logger.Error("RunHistory has no players — cannot determine character.");
                return;
            }

            var characterId = history.Players[0].Character;
            CharacterModel? charModel = null;
            try
            {
                charModel = ModelDb.GetByIdOrNull<CharacterModel>(characterId);
            }
            catch (Exception ex)
            {
                MainFile.Logger.Warn($"ModelDb.GetByIdOrNull<CharacterModel> failed ({ex.Message}), falling back to AllCharacters search.");
            }

            // Fallback: linear search through AllCharacters
            if (charModel == null)
            {
                foreach (var c in ModelDb.AllCharacters)
                {
                    if (c.Id == characterId) { charModel = c; break; }
                }
            }

            if (charModel == null)
            {
                MainFile.Logger.Error($"Could not find CharacterModel for {characterId} — cannot start run.");
                return;
            }

            // Convert act ModelIds from history to ActModel objects
            IReadOnlyList<ActModel>? actModels = null;
            if (history.Acts != null && history.Acts.Count > 0)
            {
                var acts = new List<ActModel>();
                foreach (var actId in history.Acts)
                {
                    ActModel? act = null;
                    try { act = ModelDb.GetByIdOrNull<ActModel>(actId); }
                    catch { /* skip unrecognized acts */ }
                    if (act != null) acts.Add(act);
                }
                if (acts.Count > 0) actModels = acts.AsReadOnly();
            }

            var seed = history.Seed;
            var ascension = history.Ascension;

            MainFile.Logger.Info($"Starting replay: seed={seed}, character={characterId}, ascension={ascension}, acts={actModels?.Count ?? 0}");

            _ = game.StartNewSingleplayerRun(
                charModel,
                shouldSave: true,
                acts: actModels,
                modifiers: Array.Empty<ModifierModel>(),
                seed: seed,
                ascensionLevel: ascension,
                dailyTime: null
            );
        }
        catch (Exception ex)
        {
            MainFile.Logger.Error($"Error in RunStarter.DoStartRun: {ex.Message}\n{ex.StackTrace}");
        }
    }
}
