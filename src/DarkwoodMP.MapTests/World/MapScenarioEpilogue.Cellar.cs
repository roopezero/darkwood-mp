using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static DarkwoodMP.World.MapScenario;

namespace DarkwoodMP.World
{
    /// The epilogue street's building: its stairs to the cellar and the
    /// steps their events run, for reading by hand.
    public static partial class MapScenarioEpilogue
    {
        /// Parts of names of the building's floors and stairs (Polish:
        /// piwnica cellar, pietro floor, parter ground floor, klatka
        /// stairwell, podmiana swap).
        private static readonly string[] CellarWords =
        {
            "piwnic", "pietro", "parter", "klatk", "podmian", "shadow",
            "zgas",
        };

        /// <summary>
        /// "epicellar-dump [TAG]": every scripted event in the first part
        /// that names the building's floors or stairs, or acts on them:
        /// each step's type, how it changes its targets, and each target
        /// (its path, whether it's active, its components). To
        /// BepInEx/dwmp-street-ROLE-cellar[TAG].txt.
        /// </summary>
        private static IEnumerator CellarDump(string[] a, Result r)
        {
            yield return new WaitForSeconds(1f);
            Location loc = null;
            if (D != null)
            {
                loc = D.dreamLocation;
            }

            if (loc == null)
            {
                r.Fail($"no dream location: {Where()}");
                yield break;
            }

            Transform root = loc.transform;
            var lines = new List<string> { Where() };
            foreach (var o in D.preset.outcomes)
            {
                if (o != null)
                {
                    lines.Add($"outcome \"{o.name}\"");
                }
            }

            int events = 0;
            foreach (var ge in loc.GetComponentsInChildren<GameEvents>(true))
            {
                if (DumpCellarEvents(lines, root, ge))
                {
                    events++;
                }
            }

            foreach (var et in loc.GetComponentsInChildren<EventTriggers>(true))
            {
                foreach (var t in et.eventTriggers)
                {
                    string to = "none";
                    if (t.gameEvents != null)
                    {
                        to = PathIn(root, t.gameEvents.transform);
                    }

                    string path = PathIn(root, et.transform);
                    if (!Named(path) && !Named(to))
                    {
                        continue;
                    }

                    lines.Add(
                        $"trigger {path} {t.type} multi {t.multipleFire} "
                            + $"fired {t.fired} -> {to}");
                }
            }

            string tag = "-cellar";
            if (a.Length > 0)
            {
                tag += a[0];
            }

            WriteStreet(lines, tag);
            r.Info = $"{events} event(s) about the building";
        }

        private static bool DumpCellarEvents(
            List<string> lines, Transform root, GameEvents ge)
        {
            var steps = new List<string>();
            bool named = Named(PathIn(root, ge.transform));
            int i = 0;
            foreach (var e in ge.events)
            {
                i++;
                if (e == null)
                {
                    continue;
                }

                var targets = new List<string>();
                foreach (var go in e.targetGameObjects)
                {
                    if (go == null)
                    {
                        continue;
                    }

                    string path = PathIn(root, go.transform);
                    named = named || Named(path);
                    targets.Add(
                        $"{path}[{go.activeSelf}; {Parts(go)}]");
                }

                string to = "";
                if (e.targetTransform != null)
                {
                    to = " to " + PathIn(root, e.targetTransform);
                }

                steps.Add(
                    $"  {i} {e.type} {e.gameObjectModifyType} active "
                        + $"{e.activeModifier} delay {e.delay} value "
                        + $"{e.Value}{to} parents {e.targetParents.Count} "
                        + $"unique {e.targetUniqueObjects.Count}: "
                        + string.Join(", ", targets));
            }

            if (!named)
            {
                return false;
            }

            lines.Add(
                $"events {PathIn(root, ge.transform)} multi "
                    + $"{ge.multipleFire} fired {ge.fired}");
            lines.AddRange(steps);
            return true;
        }

        private static bool Named(string path)
        {
            string low = path.ToLowerInvariant();
            foreach (string w in CellarWords)
            {
                if (low.Contains(w))
                {
                    return true;
                }
            }

            return false;
        }

        /// A target's components, and how many colliders it and its
        /// children have.
        private static string Parts(GameObject go)
        {
            var names = new List<string>();
            foreach (var c in go.GetComponents<Component>())
            {
                if (c != null && !(c is Transform))
                {
                    names.Add(c.GetType().Name);
                }
            }

            int colliders = go.GetComponentsInChildren<Collider>(true).Length;
            return string.Join(" ", names) + $"; colliders {colliders}";
        }
    }
}
