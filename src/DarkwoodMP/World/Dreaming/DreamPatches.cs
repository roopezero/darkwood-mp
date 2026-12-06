using HarmonyLib;

namespace DarkwoodMP.World.Dreaming
{
    /// <summary>
    /// A level taken at the stove (SkillsMenu.confirmSkills): a client's
    /// brings no dream of its own, the host's level dream is drawn at once
    /// (DreamSync), and the shared level counts it (Progression, which runs
    /// with no session too, as it does playing alone).
    /// </summary>
    [HarmonyPatch(typeof(SkillsMenu), nameof(SkillsMenu.confirmSkills))]
    static class SkillsMenuConfirmSkills
    {
        static void Prefix(out bool __state)
        {
            __state = false;
            CoopSession coop = Coop.Current;
            if (coop != null)
            {
                __state =
                    coop.Dreaming.Confirming(Singleton<Dreams>.Instance);
            }
        }

        static void Postfix(bool __state)
        {
            CoopSession coop = Coop.Current;
            if (coop != null)
            {
                coop.Dreaming.Confirmed(Singleton<Dreams>.Instance, __state);
            }

            Plugin plugin = Plugin.Instance;
            if (plugin != null && plugin.Host != null)
            {
                plugin.Host.Progress.LevelTaken();
            }
        }
    }

    /// The game drew a dream: the host's level dream goes to everyone.
    [HarmonyPatch(typeof(Dreams), nameof(Dreams.getPreset))]
    static class DreamsGetPreset
    {
        static void Postfix(DreamPreset __result)
        {
            CoopSession coop = Coop.Current;
            if (coop != null)
            {
                coop.Dreaming.PresetChosen(__result);
            }
        }
    }

    /// Our dream is about to end: everyone's shared dream ends.
    [HarmonyPatch(typeof(Dreams), nameof(Dreams.initiateEndDreaming))]
    static class DreamsInitiateEndDreaming
    {
        static void Prefix(Dreams __instance)
        {
            CoopSession coop = Coop.Current;
            if (coop != null)
            {
                coop.Dreaming.Ending(__instance);
            }
        }
    }

    /// Our game's dream transition starts: a story dream every player
    /// dreams together is sent at once.
    [HarmonyPatch(typeof(DreamTransition), nameof(DreamTransition.transition))]
    static class DreamTransitionTransition
    {
        static void Prefix(DreamTransition __instance)
        {
            CoopSession coop = Coop.Current;
            if (coop != null)
            {
                coop.Dreaming.TransitionStarts(__instance);
            }
        }
    }

    /// Our game started dreaming.
    [HarmonyPatch(typeof(Dreams), nameof(Dreams.startDreaming))]
    static class DreamsStartDreaming
    {
        static void Postfix()
        {
            CoopSession coop = Coop.Current;
            if (coop != null)
            {
                coop.Dreaming.Started();
            }
        }
    }

    /// Our dream ended: the shared dream is forgotten once it's over.
    [HarmonyPatch(typeof(Dreams), nameof(Dreams.endDreaming))]
    static class DreamsEndDreaming
    {
        static void Postfix(Dreams __instance)
        {
            CoopSession coop = Coop.Current;
            if (coop != null)
            {
                coop.Dreaming.AfterEnd(__instance);
            }
        }
    }

    /// <summary>
    /// A world starts loading (a new game, or a save through
    /// UI.initLoadGame): no dream transition is playing, so the game's
    /// Core.EnteringDream goes off. It is a static, set by
    /// DreamTransition.transition and cleared only when the transition
    /// fades out or a dream ends, so a transition cut short (the epilogue
    /// going on to the credits) left it on into the next world: there the
    /// player's inputs were cleared every frame (Player.Update) and the host
    /// took itself to be entering a dream, so it never followed a joiner
    /// into the village cellar's (seen in map:cellar after map:epibed2).
    /// Played alone too.
    /// </summary>
    [HarmonyPatch(typeof(UI), nameof(UI.initNewGame))]
    static class UIInitNewGame
    {
        static void Prefix()
        {
            if (Core.EnteringDream)
            {
                Plugin.Log.LogInfo(
                    "[dream] a dream transition was left on from before: "
                        + "off for the new world");
                Core.EnteringDream = false;
            }
        }
    }
}
