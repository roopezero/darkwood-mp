using HarmonyLib;

namespace DarkwoodMP.World.Story
{
    /// <summary>
    /// A game started at the epilogue goes into it where the game would
    /// lift the loading screen and show chapter 1 (EpilogueStart). Works
    /// with no session too: Start Game starts the world before hosting.
    /// </summary>
    [HarmonyPatch(typeof(WorldGenerator), nameof(WorldGenerator.tweenLoading))]
    static class WorldGeneratorTweenLoading
    {
        static void Prefix()
        {
            Plugin.Instance.Host.EpilogueStart.BeforeReveal();
        }

        static void Postfix()
        {
            Plugin.Instance.Host.EpilogueStart.AfterReveal();
        }
    }
}
