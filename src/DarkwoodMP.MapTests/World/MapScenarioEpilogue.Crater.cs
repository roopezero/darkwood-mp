using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static DarkwoodMP.World.MapScenario;

namespace DarkwoodMP.World
{
    /// The epilogue's later parts played together: their enemies are the
    /// host's (a joiner's own are frozen and the host's shown), and the
    /// Being's fire burns in every game.
    public static partial class MapScenarioEpilogue
    {
        /// <summary>
        /// "epicrater-dump": what our current part holds, for reading by
        /// hand: its characters (net id, frozen, running) and what burns.
        /// The list goes to BepInEx/dwmp-crater.txt.
        /// </summary>
        private static IEnumerator CraterDump(string[] a, Result r)
        {
            yield return new WaitForSeconds(3f);
            var lines = new List<string> { Where() };
            var coop = Coop.Current;
            foreach (var c in Object.FindObjectsOfType<Character>(true))
            {
                if (c == null)
                {
                    continue;
                }

                uint id = 0;
                bool net = coop != null && coop.Enemies.NetIdOf(c, out id);
                bool frozen = coop != null && coop.Enemies.Frozen.Contains(c);
                Vector3 at = c.transform.position;
                string parent = "none";
                if (c.transform.parent != null)
                {
                    parent = c.transform.parent.name;
                }

                lines.Add(
                    $"char {c.name} at {at.x:0},{at.z:0} active "
                        + $"{c.gameObject.activeInHierarchy} enabled "
                        + $"{c.enabled} hp {c.health:0} alive {c.alive} "
                        + $"eligible {Combat.NetEnemies.Eligible(c)} net "
                        + $"{net} #{id} frozen {frozen} under {parent}");
            }

            int burns = 0;
            foreach (var b in Object.FindObjectsOfType<Burn>(false))
            {
                burns++;
                lines.Add($"burn {b.name}");
            }

            int fires = 0;
            foreach (var ps in Object.FindObjectsOfType<ParticleSystem>(false))
            {
                string n = ps.name.ToLowerInvariant();
                if (ps.isPlaying && (n.Contains("fire") || n.Contains("flame")))
                {
                    fires++;
                }
            }

            lines.Add($"fire particles playing {fires}");
            var loc = D.dreamLocation;
            if (loc != null)
            {
                var all = loc.GetComponentsInChildren<GameEvents>(true);
                foreach (var ge in all)
                {
                    lines.Add($"events {ge.name} fired {ge.fired}");
                    if (ge.name.Contains("Istota")
                        || ge.name.Contains("fire_START")
                        || ge.name.Contains("wokol")
                        || ge.name.Contains("Escape_1"))
                    {
                        AddSteps(lines, ge);
                    }
                }

                var triggers = loc.GetComponentsInChildren<EventTriggers>(true);
                foreach (var et in triggers)
                {
                    if (!et.name.Contains("Istota"))
                    {
                        continue;
                    }

                    foreach (var t in et.eventTriggers)
                    {
                        string events = "none";
                        if (t.gameEvents != null)
                        {
                            events = t.gameEvents.name;
                        }

                        lines.Add(
                            $"trigger {et.name} {t.type} -> {events} "
                                + $"item {t.reactsToItemType}");
                    }
                }
            }

            string tag = "";
            if (a.Length > 0)
            {
                tag = "-" + a[0];
            }

            WriteCrater(lines, tag);
            r.Info = $"{Where()}; burns {burns} fire particles {fires}";
        }

        private static void AddSteps(List<string> lines, GameEvents ge)
        {
            if (ge.events == null)
            {
                return;
            }

            foreach (var e in ge.events)
            {
                if (e == null)
                {
                    continue;
                }

                var names = new List<string>();
                foreach (var go in e.targetGameObjects)
                {
                    if (go != null)
                    {
                        names.Add(go.name);
                    }
                }

                lines.Add(
                    $"  step {e.type} {e.Value} delay {e.delay} -> "
                        + string.Join(",", names));
            }
        }

        private static void WriteCrater(List<string> lines, string tag)
        {
            try
            {
                string role = "client";
                if (Plugin.Instance.Host.Session.IsHost)
                {
                    role = "host";
                }

                string path = Path.Combine(
                    BepInEx.Paths.BepInExRootPath,
                    $"dwmp-crater-{role}{tag}.txt");
                File.WriteAllLines(path, lines);
            }
            catch (IOException e)
            {
                Plugin.Log.LogWarning($"[map] couldn't write the crater: {e}");
            }
        }
    }
}
