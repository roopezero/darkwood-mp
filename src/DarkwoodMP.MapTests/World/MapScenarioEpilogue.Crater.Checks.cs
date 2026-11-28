using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using DarkwoodMP.Combat;
using DarkwoodMP.World.Story;
using UnityEngine;
using static DarkwoodMP.World.MapScenario;

namespace DarkwoodMP.World
{
    /// The crater's checks: the host's enemies in both games, a death by
    /// either player, and the Being's two burnings and their fire.
    public static partial class MapScenarioEpilogue
    {
        /// How far from where the host has one of its enemies our copy may
        /// stand (it moves between two states).
        private const float CopyTolerance = 400f;

        private static void RegisterCrater()
        {
            Add("epicrater-dump", CraterDump, timeout: 30f);
            Add("epicrater-enemies", CraterEnemies, timeout: 60f);
            Add("epicrater-kill", CraterKill, timeout: 60f);
            Add("epicrater-dead", CraterDead, timeout: 60f);
            Add("epicrater-being", CraterBeing, timeout: 90f);
            Add("epicrater-being-burned", CraterBeingBurned, timeout: 90f);
            Add("epicrater-fire", CraterFire, timeout: 120f);
        }

        /// <summary>
        /// "epicrater-enemies [LIST]": the crater's enemies are the host's.
        /// Host: our tracked enemies near our player, as LIST (net id, x, z;
        /// joined by ";"); with "being", near the Being (we walk there).
        /// Client, with the host's LIST: none of our own enemies near us
        /// runs (they're frozen), and each of the host's
        /// within its range of us is shown here by id, near the host's spot
        /// (we walk up to the first of them first).
        /// </summary>
        private static IEnumerator CraterEnemies(string[] a, Result r)
        {
            yield return new WaitForSeconds(3f);
            var coop = Coop.Current;
            if (Plugin.Instance.Host.Session.IsHost)
            {
                // "being": by the Being first, where the fight is.
                Character being = BeingOf("2");
                if (a.Length > 0 && a[0] == "being" && being != null)
                {
                    yield return Walk(being.transform.position, 600f);
                    yield return new WaitForSeconds(2f);
                }

                var list = new List<string>();
                foreach (var c in DreamEnemies())
                {
                    if (coop.Enemies.NetIdOf(c, out uint id))
                    {
                        Vector3 at = c.transform.position;
                        list.Add($"{id}:{at.x:0}:{at.z:0}");
                    }
                }

                string joined = string.Join(";", list);
                if (list.Count == 0)
                {
                    joined = "none";
                }

                r.Info = $"{joined} n={list.Count}";
                if (list.Count == 0)
                {
                    r.Fail($"no enemies of ours in the crater: {Where()}");
                }

                yield break;
            }

            // Near the host's enemies, so the host sends them to us.
            if (a.Length > 0 && a[0].Contains(":"))
            {
                string[] head = a[0].Split(';')[0].Split(':');
                var spot = new Vector3(
                    float.Parse(head[1], CultureInfo.InvariantCulture),
                    P.transform.position.y,
                    float.Parse(head[2], CultureInfo.InvariantCulture));
                if (Flat(spot - P.transform.position) > 2000f)
                {
                    yield return Walk(spot, 600f);
                    yield return new WaitForSeconds(3f);
                }
            }

            int running = 0;
            string first = "none";
            foreach (var c in DreamEnemies())
            {
                bool copy = coop.Enemies.NetIdOf(c, out _);
                if (!copy && c.enabled && !coop.Enemies.Frozen.Contains(c))
                {
                    running++;
                    first = c.name;
                }
            }

            int shown = 0;
            int missing = 0;
            string lost = "";
            Vector3 us = P.transform.position;
            if (a.Length > 0 && a[0].Contains(":"))
            {
                foreach (string item in a[0].Split(';'))
                {
                    string[] parts = item.Split(':');
                    uint id = uint.Parse(
                        parts[0], CultureInfo.InvariantCulture);
                    var at = new Vector3(
                        float.Parse(parts[1], CultureInfo.InvariantCulture),
                        0f,
                        float.Parse(parts[2], CultureInfo.InvariantCulture));
                    if (Flat(at - us) > NetEnemies.RelevantRange * 0.9f)
                    {
                        continue;
                    }

                    var c = coop.Enemies.CharacterOf(id);
                    if (c != null && c.gameObject.activeInHierarchy
                        && Flat(c.transform.position - at) < CopyTolerance)
                    {
                        shown++;
                    }
                    else
                    {
                        missing++;
                        lost = $"#{id}";
                    }
                }
            }

            r.Info =
                $"shown {shown} missing {missing} {lost}; ours running "
                    + $"{running} ({first})";
            if (running > 0)
            {
                r.Fail($"our own enemies run here: {r.Info}");
            }
            else if (shown == 0 || missing > 0)
            {
                r.Fail($"not the host's enemies here: {r.Info}");
            }
        }

        private static float Flat(Vector3 v) =>
            new Vector2(v.x, v.z).magnitude;

        /// <summary>
        /// The living creatures of our current part near our player (within
        /// the host's range), copies of the host's included.
        /// </summary>
        private static List<Character> DreamEnemies()
        {
            var found = new List<Character>();
            if (P == null)
            {
                return found;
            }

            Vector3 us = P.transform.position;
            foreach (var c in Object.FindObjectsOfType<Character>(false))
            {
                if (c != null && NetEnemies.Eligible(c)
                    && NetEnemies.InPlay(c) && c.npc == null
                    && Flat(c.transform.position - us)
                        < NetEnemies.RelevantRange * 0.9f)
                {
                    found.Add(c);
                }
            }

            return found;
        }

        /// <summary>
        /// "epicrater-kill": our player walks up to and kills the host's
        /// enemy nearest us (on a client, a copy: the hit goes to the
        /// host). Its net id is the first word.
        /// </summary>
        private static IEnumerator CraterKill(string[] a, Result r)
        {
            var coop = Coop.Current;
            Character best = null;
            uint bestId = 0;
            float near = float.MaxValue;
            foreach (var c in DreamEnemies())
            {
                float d = Flat(c.transform.position - P.transform.position);
                if (coop.Enemies.NetIdOf(c, out uint id) && d < near)
                {
                    best = c;
                    bestId = id;
                    near = d;
                }
            }

            if (best == null)
            {
                r.Fail($"no enemy of the host's near us: {Where()}");
                yield break;
            }

            yield return Walk(best.transform.position, 250f);
            float until = Time.realtimeSinceStartup + 30f;
            while (Time.realtimeSinceStartup < until && Alive(best))
            {
                Character target = best;
                AsPlayer(() => target.getHit(
                    20f, P.transform, false, true, false));
                yield return new WaitForSeconds(0.5f);
            }

            r.Info = $"{bestId} {best.name} dead {!Alive(best)}";
            if (Alive(best))
            {
                r.Fail($"didn't die here: {r.Info}");
            }
        }

        private static bool Alive(Character c) =>
            c != null && NetEnemies.InPlay(c);

        /// <summary>
        /// "epicrater-dead ID": the host's enemy ID died here too.
        /// </summary>
        private static IEnumerator CraterDead(string[] a, Result r)
        {
            uint id = uint.Parse(a[0], CultureInfo.InvariantCulture);
            var coop = Coop.Current;
            float until = Time.realtimeSinceStartup + 30f;
            while (Time.realtimeSinceStartup < until
                && Alive(coop.Enemies.CharacterOf(id)))
            {
                yield return new WaitForSeconds(0.5f);
            }

            var c = coop.Enemies.CharacterOf(id);
            r.Info = $"#{id} here {c != null} alive {Alive(c)}";
            if (Alive(c))
            {
                r.Fail($"still alive here: {r.Info}");
            }
        }

        /// <summary>
        /// "epicrater-being N": our player walks up to and burns the Being's
        /// level N (Istota_lvN) to death, as the flamethrower's hits do; its
        /// events (Istota_lvN_events) then run here and are shared.
        /// </summary>
        private static IEnumerator CraterBeing(string[] a, Result r)
        {
            string level = a[0];
            Character being = BeingOf(level);
            if (being == null)
            {
                r.Fail($"no Istota_lv{level} here: {Where()}");
                yield break;
            }

            GameEvents events = EventsNamed($"Istota_lv{level}_events");
            yield return Walk(being.transform.position, 300f);
            float until = Time.realtimeSinceStartup + 40f;
            while (Time.realtimeSinceStartup < until
                && !(events != null && events.fired))
            {
                if (being.alive)
                {
                    AsPlayer(() => being.getHit(
                        20f, P.transform, false, true, false));
                }

                yield return new WaitForSeconds(0.5f);
            }

            r.Info =
                $"Istota_lv{level} alive {being.alive} hp "
                    + $"{being.health:0}; events fired "
                    + $"{events != null && events.fired}; shared "
                    + $"{BurnShared()} {LastBurnShared()}";
            if (events == null || !events.fired)
            {
                r.Fail($"the Being didn't burn: {r.Info}");
            }
        }

        /// <summary>
        /// "epicrater-being-burned N": the other player's burning of the
        /// Being's level N ran in our game too.
        /// </summary>
        private static IEnumerator CraterBeingBurned(string[] a, Result r)
        {
            string level = a[0];
            GameEvents events = EventsNamed($"Istota_lv{level}_events");
            float until = Time.realtimeSinceStartup + 40f;
            while (Time.realtimeSinceStartup < until
                && !(events != null && events.fired))
            {
                yield return new WaitForSeconds(0.5f);
            }

            r.Info =
                $"Istota_lv{level}_events found {events != null} fired "
                    + $"{events != null && events.fired}; shared "
                    + $"{BurnShared()} {LastBurnShared()}";
            if (events == null || !events.fired)
            {
                r.Fail($"the Being didn't burn here: {r.Info}");
            }
        }

        /// <summary>
        /// "epicrater-fire": the fire the Being's death starts burns here:
        /// the fire on the Being, then the fires around it (shown as
        /// event_fire_START_FIRE and event_fire_wokolIstoty_crater do).
        /// </summary>
        private static IEnumerator CraterFire(string[] a, Result r)
        {
            float until = Time.realtimeSinceStartup + 60f;
            int on = 0;
            int around = 0;
            while (Time.realtimeSinceStartup < until
                && !(on > 0 && around > 0))
            {
                yield return new WaitForSeconds(1f);
                on = ActiveNamed("epilog_cz2_fire_ISTOTA_01");
                around = ActiveNamed("epilog_cz2_fire_light_03_main");
            }

            r.Info = $"fire on the Being {on}; fires around it {around}";
            if (on == 0 || around == 0)
            {
                r.Fail($"no fire here: {r.Info}");
            }
        }

        private static int ActiveNamed(string name)
        {
            int n = 0;
            var loc = D.dreamLocation;
            if (loc == null)
            {
                return 0;
            }

            foreach (var t in loc.GetComponentsInChildren<Transform>(false))
            {
                if (t.name == name)
                {
                    n++;
                }
            }

            return n;
        }

        private static Character BeingOf(string level)
        {
            string name = $"Istota_lv{level}";
            foreach (var c in Object.FindObjectsOfType<Character>(false))
            {
                if (c != null && c.name == name)
                {
                    return c;
                }
            }

            return null;
        }

        private static GameEvents EventsNamed(string name)
        {
            foreach (var ge in Object.FindObjectsOfType<GameEvents>(true))
            {
                if (ge != null && ge.name == name)
                {
                    return ge;
                }
            }

            return null;
        }

        /// Whether the Being's own death was shared.
        private static bool LastBurnShared()
        {
            CoopSession coop = Coop.Current;
            return coop != null && coop.Epilogue.LastBurnShared;
        }
    }
}
