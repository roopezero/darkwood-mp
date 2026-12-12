using System.Collections;
using DarkwoodMP.World.Joining;
using UnityEngine;
using static DarkwoodMP.World.MapScenario;

namespace DarkwoodMP.World
{
    /// A joiner's Resync (the Direct section's "Reload the host's world")
    /// from inside the epilogue.
    public static partial class MapScenarioEpilogue
    {
        private static void RegisterResync()
        {
            Add("epilogue-resync", Resync, timeout: 330f);
        }

        /// <summary>
        /// "epilogue-resync [PART]" (client): reload the host's world, as the
        /// Direct section's button does (TcpBackend.Rejoin): our old world
        /// goes, the host's loads, and we're back in the shared epilogue, in
        /// PART (the first part if none is named), still in the session.
        /// </summary>
        private static IEnumerator Resync(string[] a, Result r)
        {
            Plugin.Instance.Host.Tcp.Rejoin();
            float until = Time.realtimeSinceStartup + 60f;
            while (Time.realtimeSinceStartup < until && WorldShare.InWorld)
            {
                yield return new WaitForSeconds(0.25f);
            }

            bool left = !WorldShare.InWorld;
            until = Time.realtimeSinceStartup + 260f;
            while (Time.realtimeSinceStartup < until && !InEntered(a))
            {
                yield return new WaitForSeconds(0.5f);
            }

            yield return new WaitForSeconds(4f);
            r.Info =
                $"old world left {left}; {Where()}; session "
                    + $"{Plugin.Instance.Host.Session.Active}";
            if (!InEntered(a))
            {
                r.Fail($"not back in the epilogue's part: {r.Info}");
            }
            else if (!Playing() || !Plugin.Instance.Host.Session.Active)
            {
                r.Fail($"not in the shared epilogue: {r.Info}");
            }
        }
    }
}
