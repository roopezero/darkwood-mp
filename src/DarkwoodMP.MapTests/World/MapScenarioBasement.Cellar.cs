using System.Collections;
using System.Linq;
using System.Text;
using DarkwoodMP.Combat;
using DarkwoodMP.Sync;
using DarkwoodMP.Sync.Players;
using UnityEngine;
using static DarkwoodMP.World.MapScenario;

namespace DarkwoodMP.World
{
    /// <summary>
    /// The cellar dream's barricade, its moving tunnel and its chomper
    /// (tools/tests/map_scenario_cellar.py). A thing's state is a short
    /// word ("cellar-state"): the trigger object's own state (active, an
    /// item's health, a character alive), its triggers' fired flags, and
    /// each object its steps act on (active, spot in the dream). Another
    /// game's word is checked with "cellar-state-is", through the map
    /// driver's "{WHO:1}" (the first word of WHO's last reply).
    /// </summary>
    public static partial class MapScenarioBasement
    {
        private static void RegisterCellar()
        {
            Add("cellar-scan", CellarScan, timeout: 30f);
            Add("cellar-state", State, timeout: 20f);
            Add("cellar-state-is", StateIs, timeout: 60f);
            Add("cellar-hit", Hit, timeout: 60f);
            Add("cellar-move", Move, timeout: 40f);
            Add("cellar-turn", Turn, timeout: 30f);
            Add("cellar-chomper-kill", ChomperKill, timeout: 120f);
            Add("cellar-back", Back, timeout: 60f);
            Add("cellar-watch", Watch, timeout: 120f);
        }

        /// The trigger object NAME in the dream: its name, or its name's
        /// first word (the tunnel's "move - ..." and "stop - ...").
        private static EventTriggers Named(string name)
        {
            return InDream<EventTriggers>().FirstOrDefault(
                x => x.name == name || x.name.StartsWith(name + " "));
        }

        private static string Rel(GameObject go)
        {
            var p = D.dreamLocation.transform.InverseTransformPoint(
                go.transform.position);
            int x = Mathf.RoundToInt(p.x / 10f) * 10;
            int z = Mathf.RoundToInt(p.z / 10f) * 10;
            return $"{x},{z}";
        }

        /// <summary>
        /// Our player goes to TO at once: through a spot far off, so the
        /// host's move check takes both jumps as the game moving the player
        /// (MoveRules.Teleport), not as a client running too fast.
        /// </summary>
        private static IEnumerator Hop(Vector3 to)
        {
            var from = Player.Instance.transform.position;
            if (Vector3.Distance(from, to) > MoveRules.TripLanding)
            {
                Place(to + new Vector3(0f, 0f, -2f * MoveRules.Teleport));
                yield return new WaitForSeconds(2f * MoveRules.Window);
            }

            Place(to);
            yield return new WaitForSeconds(2f * MoveRules.Window);
        }

        /// <summary>
        /// "cellar-watch NAME SECS" (either): log NAME's state word each
        /// second for SECS.
        /// </summary>
        private static IEnumerator Watch(string[] a, Result r)
        {
            var et = Named(a[0]);
            if (et == null)
            {
                r.Fail($"no {a[0]} in the dream");
                yield break;
            }

            float until = Time.realtimeSinceStartup + F(a[1]);
            string last = null;
            while (Time.realtimeSinceStartup < until)
            {
                string now = StateOf(et);
                if (now != last)
                {
                    Plugin.Log.LogInfo($"[cellar] {a[0]}: {now}");
                    last = now;
                }

                yield return new WaitForSeconds(0.5f);
            }

            r.Info = last;
        }

        private static string Flag(bool on, string yes, string no)
        {
            if (on)
            {
                return yes;
            }

            return no;
        }

        /// The state word of a trigger object (no spaces).
        private static string StateOf(EventTriggers et)
        {
            var sb = new StringBuilder();
            sb.Append(Flag(et.gameObject.activeInHierarchy, "A", "I"));
            var item = et.GetComponent<Item>();
            if (item != null)
            {
                sb.Append($"h{item.health}");
                sb.Append(Flag(item.destroyed, "x", ""));
            }

            var ch = et.GetComponent<Character>();
            if (ch != null)
            {
                sb.Append(Flag(ch.alive, "live", "dead"));
            }

            foreach (var t in et.eventTriggers)
            {
                if (t == null)
                {
                    continue;
                }

                // A repeating trigger's fired flag is never read (it fires
                // again either way), and a game that ran none of its steps
                // (its events' object inactive) doesn't share it.
                if (t.multipleFire)
                {
                    sb.Append("m");
                }
                else
                {
                    sb.Append(Flag(t.fired, "F", "f"));
                }

                if (t.gameEvents == null || t.gameEvents.events == null)
                {
                    continue;
                }

                foreach (var e in t.gameEvents.events)
                {
                    if (e == null)
                    {
                        continue;
                    }

                    foreach (var go in e.targetGameObjects)
                    {
                        if (go != null)
                        {
                            sb.Append(
                                "|" + Flag(go.activeSelf, "a", "i")
                                    + Rel(go));
                        }
                    }
                }
            }

            return sb.ToString();
        }

        private static string Targets(GameEvent e)
        {
            var names = e.targetGameObjects
                .Where(go => go != null)
                .Select(go => $"{go.name}@{Rel(go)}/{go.activeSelf}");
            string to = "-";
            if (e.targetTransform != null)
            {
                to = $"{e.targetTransform.name}@"
                    + Rel(e.targetTransform.gameObject);
            }

            return $"{e.type}/{e.gameObjectModifyType} "
                + $"[{string.Join(" ", names)}] unique "
                + $"[{string.Join(" ", e.targetUniqueObjects)}] parents "
                + $"{e.targetParents.Count} to {to} "
                + $"mod {e.activeModifier} delay {e.delay}";
        }

        /// <summary>
        /// "cellar-scan" (either): log the barricade's, the chomper's and
        /// the tunnel's trigger objects: their components and what each of
        /// their steps acts on.
        /// </summary>
        private static IEnumerator CellarScan(string[] a, Result r)
        {
            string[] names =
            {
                "dream_village_cellar_barricade",
                "dream_village_cellar_onHitbarricadeContinued",
                "ChomperBlack", "event_chomper_activ_dream_cellar",
                "move", "stop", "EVENT_AREA_KONIECSNU", "usun_gdy_podejdzie",
            };

            var sb = new StringBuilder();
            foreach (string n in names)
            {
                var et = Named(n);
                if (et == null)
                {
                    sb.Append($"\n  {n}: none");
                    continue;
                }

                var comps = et.GetComponents<Component>()
                    .Where(c => c != null)
                    .Select(c => c.GetType().Name);
                sb.Append(
                    $"\n  {et.name} at {Rel(et.gameObject)} parent "
                        + $"{et.transform.parent.name}: "
                        + $"{string.Join(",", comps)} state {StateOf(et)}");
                foreach (var t in et.eventTriggers)
                {
                    if (t == null || t.gameEvents == null)
                    {
                        continue;
                    }

                    foreach (var e in t.gameEvents.events)
                    {
                        if (e != null)
                        {
                            sb.Append($"\n    {Targets(e)}");
                        }
                    }
                }
            }

            Plugin.Log.LogInfo($"[cellar] scan:{sb}");
            r.Info = "in the log";
            yield break;
        }

        /// <summary>
        /// "cellar-state NAME" (either): the state word of the dream's
        /// trigger object NAME, as the reply's first word.
        /// </summary>
        private static IEnumerator State(string[] a, Result r)
        {
            var et = Named(a[0]);
            if (et == null)
            {
                r.Fail($"no {a[0]} in the dream");
                yield break;
            }

            r.Info = StateOf(et);
        }

        /// <summary>
        /// "cellar-state-is NAME WORD" (either): the state word of NAME
        /// becomes WORD here (another game's).
        /// </summary>
        private static IEnumerator StateIs(string[] a, Result r)
        {
            var et = Named(a[0]);
            if (et == null)
            {
                r.Fail($"no {a[0]} in the dream");
                yield break;
            }

            float until = Time.realtimeSinceStartup + 45f;
            while (StateOf(et) != a[1] && Time.realtimeSinceStartup < until)
            {
                yield return new WaitForSeconds(0.3f);
            }

            r.Info = StateOf(et);
            if (r.Info != a[1])
            {
                r.Fail($"want {a[1]}, have {r.Info}");
            }
        }

        /// <summary>
        /// "cellar-hit NAME N DAMAGE" (either): our player hits the item
        /// NAME N times for DAMAGE, a second apart; the reply's first word
        /// is its state word after.
        /// </summary>
        private static IEnumerator Hit(string[] a, Result r)
        {
            var et = Named(a[0]);
            Item item = null;
            if (et != null)
            {
                item = et.GetComponent<Item>();
            }

            if (item == null)
            {
                r.Fail($"no item {a[0]} in the dream");
                yield break;
            }

            var p = Player.Instance;
            yield return Hop(
                item.transform.position + new Vector3(60f, 0f, 0f));
            int times = int.Parse(a[1]);
            int damage = int.Parse(a[2]);
            int before = item.health;
            for (int i = 0; i < times && !item.destroyed; i++)
            {
                AsPlayer(() => item.getHit(damage, p.transform));
                yield return new WaitForSeconds(1f);
            }

            // The first hit's later steps settle before the state is read:
            // the "continued" object comes on 5 s after it (a joiner's game
            // runs them once the host agreed).
            yield return new WaitForSeconds(7f);
            r.Info = $"{StateOf(et)} health {before} -> {item.health}, "
                + $"broken {item.destroyed}";
            if (item.health >= before && !item.destroyed)
            {
                r.Fail($"the hits did nothing: {r.Info}");
            }
        }

        /// <summary>
        /// "cellar-move" (either): our player walks into the tunnel's
        /// "move" trigger (repeating: it moves the tunnel as a player goes
        /// deeper); the reply's first word is its state word after, which
        /// must have changed.
        /// </summary>
        private static IEnumerator Move(string[] a, Result r)
        {
            var et = Named("move");
            if (et == null || FirstOf(et) == null)
            {
                r.Fail("no move trigger in the dream");
                yield break;
            }

            string before = StateOf(et);
            var at = et.transform.position;

            // Come from a little behind it, deeper in the dream: the "stop"
            // trigger 400 behind it ends the loop (a player turning back).
            var dream = D.dreamLocation.transform;
            var local = dream.InverseTransformPoint(at);
            yield return Hop(
                dream.TransformPoint(local - new Vector3(0f, 0f, 100f)));
            Place(at);
            float until = Time.realtimeSinceStartup + 3f;
            while (StateOf(et) == before && Time.realtimeSinceStartup < until)
            {
                yield return new WaitForSeconds(0.2f);
            }

            bool walked = StateOf(et) != before;
            if (!walked)
            {
                AsPlayer(
                    () => et.fireEventTrigger(global::EventTrigger.Type.area));
            }

            until = Time.realtimeSinceStartup + 5f;
            while (StateOf(et) == before && Time.realtimeSinceStartup < until)
            {
                yield return new WaitForSeconds(0.2f);
            }

            yield return new WaitForSeconds(2f);
            r.Info = $"{StateOf(et)} (walked in {walked}; before {before}), "
                + $"we stand at {Rel(Player.Instance.gameObject)}";
            if (StateOf(et) == before)
            {
                r.Fail($"the tunnel didn't move: {r.Info}");
            }
        }

        /// <summary>
        /// "cellar-turn" (either): our player turns back in the tunnel, into
        /// its "stop" trigger (it closes both ends and stops the "move"
        /// loop); the reply's first word is the stop's state word after.
        /// </summary>
        private static IEnumerator Turn(string[] a, Result r)
        {
            var et = Named("stop");
            if (et == null || FirstOf(et) == null)
            {
                r.Fail("no stop trigger in the dream");
                yield break;
            }

            var t = FirstOf(et);
            float until = Time.realtimeSinceStartup + 5f;
            while (!et.gameObject.activeInHierarchy
                && Time.realtimeSinceStartup < until)
            {
                yield return new WaitForSeconds(0.2f);
            }

            yield return Hop(et.transform.position);
            until = Time.realtimeSinceStartup + 5f;
            while (!t.fired && Time.realtimeSinceStartup < until)
            {
                yield return new WaitForSeconds(0.2f);
            }

            yield return new WaitForSeconds(3f);
            r.Info = $"{StateOf(et)} fired {t.fired}";
            if (!t.fired)
            {
                r.Fail($"the stop didn't fire: {r.Info}");
            }
        }

        private static Character Chomper()
        {
            return InDream<Character>().FirstOrDefault(
                c => c.name.StartsWith("ChomperBlack"));
        }

        /// <summary>
        /// "cellar-chomper-kill host|client" (host): the dream's chomper is
        /// woken (its sight trigger, as our player sees it) and bites the
        /// host's player or the client's stand-in for more than a player's
        /// health; the bitten player dies in the dream.
        /// </summary>
        private static IEnumerator ChomperKill(string[] a, Result r)
        {
            var c = Chomper();
            var wake = Named("event_chomper_activ_dream_cellar");
            if (c == null || wake == null)
            {
                r.Fail("no chomper in the dream");
                yield break;
            }

            if (!c.gameObject.activeInHierarchy)
            {
                Place(c.transform.position + new Vector3(250f, 0f, 0f));
                yield return new WaitForSeconds(1f);
                var t = FirstOf(wake);
                if (t != null && !t.fired)
                {
                    var type = t.type;
                    AsPlayer(() => wake.fireEventTrigger(type));
                }
            }

            float until = Time.realtimeSinceStartup + 10f;
            while (!c.gameObject.activeInHierarchy
                && Time.realtimeSinceStartup < until)
            {
                yield return new WaitForSeconds(0.3f);
            }

            if (!c.gameObject.activeInHierarchy)
            {
                r.Fail("the chomper didn't wake");
                yield break;
            }

            yield return new WaitForSeconds(1f);
            string victim;
            if (a[0] == "host")
            {
                victim = "our player";
                Player.Instance.getHit(
                    Player.Instance.maxHealth * 2f, c.transform);
            }
            else
            {
                var proxy = NetPlayerProxy.All.Values.FirstOrDefault(
                    x => x != null && x.Owner != PlayerSync.DummyId);
                if (proxy == null)
                {
                    r.Fail("no client stand-in");
                    yield break;
                }

                victim = proxy.OwnerName;
                proxy.getHit(1000f, c.transform, false, false, true);
            }

            r.Info = $"{c.name} at {Rel(c.gameObject)} bit {victim}";
        }

        /// <summary>
        /// "cellar-back" (either): after the dream's end our player is
        /// alive, at full health and free to move.
        /// </summary>
        private static IEnumerator Back(string[] a, Result r)
        {
            var p = Player.Instance;
            float until = Time.realtimeSinceStartup + 40f;
            while (Time.realtimeSinceStartup < until
                && !(p.alive && p.health > 0f && !Core.forbidInputs
                    && !D.dreaming))
            {
                yield return new WaitForSeconds(0.5f);
            }

            r.Info = $"alive {p.alive}, health {p.health:0}, inputs "
                + $"forbidden {Core.forbidInputs}, dreaming {D.dreaming}, "
                + $"at {Fmt(p.transform.position)}";
            if (!p.alive || p.health <= 0f || Core.forbidInputs
                || D.dreaming)
            {
                r.Fail(r.Info);
            }
        }
    }
}
