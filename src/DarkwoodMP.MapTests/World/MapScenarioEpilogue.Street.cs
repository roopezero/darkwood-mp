using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static DarkwoodMP.World.MapScenario;

namespace DarkwoodMP.World
{
    /// The epilogue's looping street (its first part): the moves its
    /// triggers make (teleportObjects) as a player walks it.
    public static partial class MapScenarioEpilogue
    {
        private static void RegisterStreet()
        {
            Add("epistreet-dump", StreetDump, timeout: 30f);
            Add("epistreet-walk", StreetWalk, timeout: 60f);
            Add("epistreet-blocks", StreetBlocks, timeout: 30f);
            Add("epicellar-dump", CellarDump, timeout: 30f);
            RegisterCellar();
        }

        /// How far a block may stand from where a step expects it.
        private const float BlockSlack = 30f;

        /// <summary>
        /// "epistreet-walk Z": our player walks along the street (keeping
        /// its x) to Z in the first part's location, setting off the loop's
        /// triggers on the way, then waits for the host's answer.
        /// </summary>
        private static IEnumerator StreetWalk(string[] a, Result r)
        {
            Location loc = StreetLocation(r);
            if (loc == null)
            {
                yield break;
            }

            Transform root = loc.transform;
            float z = float.Parse(
                a[0], System.Globalization.CultureInfo.InvariantCulture);
            Vector3 me = root.InverseTransformPoint(P.transform.position);
            Vector3 to = root.TransformPoint(new Vector3(me.x, me.y, z));
            yield return Walk(to, 40f, detours: 0);
            yield return new WaitForSeconds(2f);
            me = root.InverseTransformPoint(P.transform.position);
            r.Info = $"at {me.x:0},{me.z:0}; {Blocks(root)}";
        }

        /// <summary>
        /// "epistreet-blocks P1 P2": the street's two blocks (P1 and P2, in
        /// the location) stand at these z, in our game.
        /// </summary>
        private static IEnumerator StreetBlocks(string[] a, Result r)
        {
            Location loc = StreetLocation(r);
            if (loc == null)
            {
                yield break;
            }

            Transform root = loc.transform;
            float one = float.Parse(
                a[0], System.Globalization.CultureInfo.InvariantCulture);
            float two = float.Parse(
                a[1], System.Globalization.CultureInfo.InvariantCulture);
            float until = Time.realtimeSinceStartup + 10f;
            while (Time.realtimeSinceStartup < until
                && !BlocksAt(root, one, two))
            {
                yield return new WaitForSeconds(0.25f);
            }

            Vector3 me = root.InverseTransformPoint(P.transform.position);
            r.Info = $"{Blocks(root)}; player at {me.z:0}";
            if (!BlocksAt(root, one, two))
            {
                r.Fail($"blocks not at P1 {one:0} P2 {two:0}: {r.Info}");
            }
        }

        private static Location StreetLocation(Result r)
        {
            Location loc = null;
            if (D != null)
            {
                loc = D.dreamLocation;
            }

            if (loc == null || loc.transform.Find("P1") == null)
            {
                r.Fail($"not in the street: {Where()}");
                return null;
            }

            return loc;
        }

        private static bool BlocksAt(Transform root, float one, float two)
        {
            Transform p1 = root.Find("P1");
            Transform p2 = root.Find("P2");
            return p1 != null && p2 != null
                && Mathf.Abs(p1.localPosition.z - one) <= BlockSlack
                && Mathf.Abs(p2.localPosition.z - two) <= BlockSlack;
        }

        private static string Blocks(Transform root)
        {
            Transform p1 = root.Find("P1");
            Transform p2 = root.Find("P2");
            if (p1 == null || p2 == null)
            {
                return "no blocks";
            }

            return $"P1 {p1.localPosition.z:0} P2 {p2.localPosition.z:0}";
        }

        /// <summary>
        /// "epistreet-dump [TAG]": the first part's moving pieces, for
        /// reading by hand: every trigger whose events move things
        /// (teleportObjects), what they move and where to, and each piece's
        /// spot. The list goes to BepInEx/dwmp-street-ROLE[-TAG].txt.
        /// </summary>
        private static IEnumerator StreetDump(string[] a, Result r)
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
            Vector3 me = root.InverseTransformPoint(P.transform.position);
            lines.Add($"player {me.x:0} {me.z:0}");
            foreach (Transform t in root)
            {
                Vector3 p = t.localPosition;
                lines.Add($"child {t.name} {p.x:0} {p.z:0}");
                foreach (Transform u in t)
                {
                    Vector3 l = root.InverseTransformPoint(u.position);
                    lines.Add($"  sub {u.name} {l.x:0} {l.z:0}");
                }
            }

            int moves = 0;
            foreach (var ge in loc.GetComponentsInChildren<GameEvents>(true))
            {
                moves += DumpMoves(lines, root, ge);
            }

            foreach (var et in loc.GetComponentsInChildren<EventTriggers>(true))
            {
                DumpTrigger(lines, root, et);
            }

            string tag = "";
            if (a.Length > 0)
            {
                tag = "-" + a[0];
            }

            WriteStreet(lines, tag);
            r.Info = $"{moves} move step(s); player {me.x:0},{me.z:0}";
        }

        private static int DumpMoves(
            List<string> lines, Transform root, GameEvents ge)
        {
            int n = 0;
            foreach (var e in ge.events)
            {
                if (e == null || e.type != GameEvent.Type.teleportObjects)
                {
                    continue;
                }

                n++;
                var names = new List<string>();
                foreach (var go in e.targetGameObjects)
                {
                    if (go != null)
                    {
                        names.Add(PathIn(root, go.transform));
                    }
                }

                string to = "none";
                if (e.targetTransform != null)
                {
                    Vector3 l = root.InverseTransformPoint(
                        e.targetTransform.position);
                    to = $"{PathIn(root, e.targetTransform)} {l.x:0},{l.z:0}";
                }

                lines.Add(
                    $"move {PathIn(root, ge.transform)} fired {ge.fired} "
                        + $"multi {ge.multipleFire} delay {e.delay} "
                        + $"active {e.activeModifier} parent "
                        + $"{e.getTargetGameObjectsFromParent} loc "
                        + $"{e.locationObjects.Count} unique "
                        + $"{e.targetUniqueObjects.Count}: "
                        + $"{string.Join(",", names)} -> {to}");
            }

            return n;
        }

        private static void DumpTrigger(
            List<string> lines, Transform root, EventTriggers et)
        {
            foreach (var t in et.eventTriggers)
            {
                if (t.gameEvents == null || !HasMove(t.gameEvents))
                {
                    continue;
                }

                string area = "";
                var c = et.GetComponent<Collider>();
                if (c != null)
                {
                    Vector3 l = root.InverseTransformPoint(c.bounds.center);
                    Vector3 s = c.bounds.size;
                    area = $" area {l.x:0},{l.z:0} size {s.x:0}x{s.z:0}";
                }

                lines.Add(
                    $"trigger {PathIn(root, et.transform)} {t.type} multi "
                        + $"{t.multipleFire} fired {t.fired} -> "
                        + $"{PathIn(root, t.gameEvents.transform)}{area} "
                        + $"active {et.gameObject.activeInHierarchy}");
            }
        }

        private static bool HasMove(GameEvents ge)
        {
            foreach (var e in ge.events)
            {
                if (e != null && e.type == GameEvent.Type.teleportObjects)
                {
                    return true;
                }
            }

            return false;
        }

        private static string PathIn(Transform root, Transform t)
        {
            var names = new List<string>();
            while (t != null && t != root)
            {
                names.Add(t.name);
                t = t.parent;
            }

            names.Reverse();
            return string.Join("/", names);
        }

        private static void WriteStreet(List<string> lines, string tag)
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
                    $"dwmp-street-{role}{tag}.txt");
                File.WriteAllLines(path, lines);
            }
            catch (IOException e)
            {
                Plugin.Log.LogWarning($"[map] couldn't write the street: {e}");
            }
        }
    }
}
