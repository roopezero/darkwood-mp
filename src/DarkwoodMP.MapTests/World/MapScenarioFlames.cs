using System.Collections;
using System.Globalization;
using HarmonyLib;
using UnityEngine;
using static DarkwoodMP.World.MapScenario;

namespace DarkwoodMP.World
{
    /// <summary>
    /// Map test steps for a flamethrower fired by one player, seen in the
    /// other's game (tools/tests/map_scenario_flames.py):
    ///
    ///   fl-mark        note the puppet flames shown so far, and our health.
    ///   fl-fire N      our player holds the military flamethrower (the
    ///                  hotbar emptied first if it's full) and fires
    ///                  it N times (Player.fireWeapon, as holding the button
    ///                  does), 0.15 s apart. Replies "SHOTS" fired.
    ///   fl-seen N      in our game, the puppet of the other player showed
    ///                  at least N flames from its gun (PuppetFx), and our
    ///                  player was hurt by none of them.
    /// </summary>
    public static class MapScenarioFlames
    {
        private const string Gun = "weapon_flamethrower_military";

        private static int _seenBefore;

        private static float _healthBefore;

        public static void Register()
        {
            Add("fl-mark", Mark, timeout: 10f);
            Add("fl-fire", Fire, timeout: 60f);
            Add("fl-seen", Seen, timeout: 30f);
        }

        private static Player P => Player.Instance;

        /// <summary>
        /// "fl-mark": note how many puppet flames this game has shown so far,
        /// and our player's health.
        /// </summary>
        private static IEnumerator Mark(string[] a, Result r)
        {
            _seenBefore = Coop.Current.PuppetFx.FlamesShown;
            _healthBefore = P.health;
            r.Info = $"{_seenBefore} shown so far";
            yield break;
        }

        private static IEnumerator Fire(string[] a, Result r)
        {
            int n = int.Parse(a[0], CultureInfo.InvariantCulture);
            InvItemClass gun = P.Hotbar.addItemType(Gun, 1);
            if (InvItemClass.isNull(gun))
            {
                // a full hotbar (the test world's host): make room
                P.Hotbar.clear();
                gun = P.Hotbar.addItemType(Gun, 1);
            }

            if (InvItemClass.isNull(gun))
            {
                r.Fail($"couldn't get a {Gun}");
                yield break;
            }

            P.switchToItem(gun);
            yield return new WaitForSeconds(1f);
            var fire = AccessTools.Method(typeof(Player), "fireWeapon");
            int shots = 0;
            for (int i = 0; i < n; i++)
            {
                P.currentItem.ammo = 100;
                fire.Invoke(P, null);
                shots++;
                yield return new WaitForSeconds(0.15f);
            }

            r.Info =
                $"{shots} shots of {P.currentItem.type} "
                    + $"({P.currentItem.baseClass.projectileAmount} each)";
        }

        private static IEnumerator Seen(string[] a, Result r)
        {
            int want = int.Parse(a[0], CultureInfo.InvariantCulture);
            float until = Time.realtimeSinceStartup + 10f;
            int seen = Coop.Current.PuppetFx.FlamesShown - _seenBefore;
            while (Time.realtimeSinceStartup < until && seen < want)
            {
                yield return new WaitForSeconds(0.25f);
                seen = Coop.Current.PuppetFx.FlamesShown - _seenBefore;
            }

            r.Info =
                $"{seen} flames shown from the puppet; health "
                    + $"{_healthBefore:0} -> {P.health:0}";
            if (seen < want)
            {
                r.Fail($"too few flames: {r.Info}");
            }
            else if (P.health < _healthBefore)
            {
                r.Fail($"the puppet's flames hurt us: {r.Info}");
            }
        }
    }
}
