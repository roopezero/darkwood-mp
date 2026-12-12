using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;
using static DarkwoodMP.World.MapScenario;

namespace DarkwoodMP.World
{
    /// The epilogue street's building (P1's): its stairs swap the ground
    /// floor (PIETRO) for the cellar (PIWNICA) in the walker's game alone.
    public static partial class MapScenarioEpilogue
    {
        private const string Building =
            "P1/_4PART_INSIDE/sub_epilog_blok_parter_01";

        private const string Stairs = Building + "/EVENT PIWNICA PIETRO";

        private static void RegisterCellar()
        {
            Add("epicellar-go", CellarGo, timeout: 60f);
            Add("epicellar-floor", CellarFloor, timeout: 30f);
            Add("epicellar-drag", CellarDrag, timeout: 60f);
            Add("epicellar-item", CellarItem, timeout: 30f);
        }

        /// <summary>
        /// "epicellar-go down|up|corridor": our player walks into the
        /// building's stairs down to the cellar (or up from it, or up to
        /// the corridor, the next part), from 200 to the side.
        /// </summary>
        private static IEnumerator CellarGo(string[] a, Result r)
        {
            Location loc = StreetLocation(r);
            if (loc == null)
            {
                yield break;
            }

            string name = Stairs + "/event_epilog_pietroPiwnica";
            if (a[0] == "up")
            {
                name = Stairs + "/event_epilog_piwnicaPietro";
            }
            else if (a[0] == "corridor")
            {
                name = Building + "/PIETRO/event_epilog_transportToCorridor";
            }

            Transform t = loc.transform.Find(name);
            Collider box = null;
            if (t != null && t.gameObject.activeInHierarchy)
            {
                box = t.GetComponent<Collider>();
            }

            if (box == null)
            {
                r.Fail($"no active {name} here: {CellarFloors(loc)}");
                yield break;
            }

            Vector3 c = box.bounds.center;
            Place(new Vector3(c.x + 200f, P.transform.position.y, c.z));
            yield return new WaitForSeconds(0.5f);
            yield return Walk(c, 10f, detours: 0);
            yield return new WaitForSeconds(3f);
            r.Info = CellarFloors(loc);
            if (D.dreamLocation != loc)
            {
                r.Info = Where();
            }
        }

        /// <summary>
        /// "epicellar-floor pietro|piwnica": in our game the building shows
        /// that floor alone.
        /// </summary>
        private static IEnumerator CellarFloor(string[] a, Result r)
        {
            Location loc = StreetLocation(r);
            if (loc == null)
            {
                yield break;
            }

            bool cellar = a[0] == "piwnica";
            float until = Time.realtimeSinceStartup + 5f;
            while (Time.realtimeSinceStartup < until
                && !FloorIs(loc, cellar))
            {
                yield return new WaitForSeconds(0.25f);
            }

            r.Info = CellarFloors(loc);
            if (!FloorIs(loc, cellar))
            {
                r.Fail($"not on {a[0]}: {r.Info}");
            }
        }

        /// <summary>
        /// "epicellar-drag pietro|piwnica": our player drags the first piece
        /// of that floor's furniture by 60 along x. Replies "INDEX X Z NAME"
        /// (its place in the location).
        /// </summary>
        private static IEnumerator CellarDrag(string[] a, Result r)
        {
            Location loc = StreetLocation(r);
            if (loc == null)
            {
                yield break;
            }

            List<Item> all = Furniture(loc, a[0]);
            int index = all.FindIndex(i => i.gameObject.activeInHierarchy);
            if (index < 0)
            {
                r.Fail(
                    $"no furniture to drag of {all.Count} on {a[0]}: "
                        + CellarFloors(loc));
                yield break;
            }

            Item it = all[index];
            var by = new Vector3(60f, 0f, 0f);
            yield return Walk(it.transform.position, 80f, detours: 0);
            Vector3 start = it.transform.position;
            bool held = false;
            yield return MapScenarioWorld.DragFor(it, by, 1f, h => held = h);
            yield return new WaitForSeconds(2.5f);
            Vector3 l = loc.transform.InverseTransformPoint(
                it.transform.position);
            r.Info =
                $"{index} {l.x.ToString("0", CultureInfo.InvariantCulture)} "
                    + $"{l.z.ToString("0", CultureInfo.InvariantCulture)} "
                    + $"{it.name} {MapScenarioWorld.Ref(it)} from "
                    + $"{Fmt(start)}";
            if (!held)
            {
                r.Fail($"{r.Info}: our drag was let go of");
            }
            else if (StateDump.Flat(it.transform.position - start) < 30f)
            {
                r.Fail($"{r.Info}: it didn't move");
            }
        }

        /// <summary>
        /// "epicellar-item FLOOR INDEX X Z": that piece of the floor's
        /// furniture stands at X Z (in the location) in our game too, shown
        /// or not.
        /// </summary>
        private static IEnumerator CellarItem(string[] a, Result r)
        {
            Location loc = StreetLocation(r);
            if (loc == null)
            {
                yield break;
            }

            List<Item> all = Furniture(loc, a[0]);
            int index = int.Parse(a[1], CultureInfo.InvariantCulture);
            var want = new Vector3(F(a[2]), 0f, F(a[3]));
            if (index >= all.Count)
            {
                r.Fail($"no piece {index} of {all.Count}");
                yield break;
            }

            Item it = all[index];
            float until = Time.realtimeSinceStartup + 8f;
            float off = Off(loc, it, want);
            while (Time.realtimeSinceStartup < until && off > 30f)
            {
                yield return new WaitForSeconds(0.25f);
                off = Off(loc, it, want);
            }

            r.Info =
                $"{it.name} {off:0} off, shown "
                    + $"{it.gameObject.activeInHierarchy}; "
                    + CellarFloors(loc);
            if (off > 30f)
            {
                r.Fail($"not where it was dragged: {r.Info}");
            }
        }

        private static float Off(Location loc, Item it, Vector3 want)
        {
            Vector3 l = loc.transform.InverseTransformPoint(
                it.transform.position);
            return StateDump.Flat(l - want);
        }

        /// A floor's draggable things (PIETRO or PIWNICA), in one order in
        /// every game.
        private static List<Item> Furniture(Location loc, string floor)
        {
            Transform cellar =
                loc.transform.Find(Building + "/" + floor.ToUpperInvariant());
            if (cellar == null)
            {
                return new List<Item>();
            }

            return cellar.GetComponentsInChildren<Item>(true)
                .Where(i => i.draggable)
                .ToList();
        }

        private static bool FloorIs(Location loc, bool cellar)
        {
            Transform up = loc.transform.Find(Building + "/PIETRO");
            Transform down = loc.transform.Find(Building + "/PIWNICA");
            return up != null && down != null
                && up.gameObject.activeSelf != cellar
                && down.gameObject.activeSelf == cellar;
        }

        private static string CellarFloors(Location loc)
        {
            Transform up = loc.transform.Find(Building + "/PIETRO");
            Transform down = loc.transform.Find(Building + "/PIWNICA");
            if (up == null || down == null)
            {
                return "no floors";
            }

            Vector3 me = loc.transform.InverseTransformPoint(
                P.transform.position);
            return $"PIETRO {up.gameObject.activeSelf} PIWNICA "
                + $"{down.gameObject.activeSelf}; player {me.x:0},{me.z:0}";
        }
    }
}
