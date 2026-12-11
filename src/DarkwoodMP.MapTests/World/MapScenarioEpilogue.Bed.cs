using System.Collections;
using System.Text;
using UnityEngine;
using static DarkwoodMP.World.MapScenario;
using Outcome = CharacterDialogue.Dialogue.Board.Outcome;

namespace DarkwoodMP.World
{
    /// <summary>
    /// Map test steps for the flat's hole and the bed's sleep ending, played
    /// by two (tools/tests/map_scenario_epibed.py and _epibed2.py): the hole
    /// takes the clothes of the player who goes in only, and a player's sleep
    /// in the bed ends the game for everyone.
    /// </summary>
    public static partial class MapScenarioEpilogue
    {
        /// The hole's use (onActivate): endDream, then 3 s later
        /// special_removeClothes on the player.
        private const string HoleEnter = "HOLE_room_epilog_01_enter";

        /// The bed's dialogue outcome that lies the player down.
        private const string LieDownEvent = "player_lieDown";

        private static void RegisterBed()
        {
            Add("epibed-dump", BedDump, timeout: 30f);
            Add("epibed-hole", BedHole, timeout: 120f);
            Add("epibed-hole-open", BedHoleOpen, timeout: 30f);
            Add("epibed-clothes", BedClothes, timeout: 60f);
            Add("epibed-puppet", BedPuppet, timeout: 30f);
            Add("epibed-free", BedFree, timeout: 60f);
            Add("epibed-clips", BedClips, timeout: 30f);
            Add("epibed-sleep", BedSleep, timeout: 60f);
            Add("epibed-ending", BedEnding, timeout: 90f);
            Add("epibed-outcomes", BedOutcomes, timeout: 400f);
        }

        /// <summary>
        /// "epibed-hole" (either game): our player goes into the flat's hole
        /// as the use key does (its trigger's onActivate; the floorboard over
        /// it must be broken here first). The shared dream takes us to the
        /// crater, and the hole's special_removeClothes, 3 s on, leaves our
        /// player naked.
        /// </summary>
        private static IEnumerator BedHole(string[] a, Result r)
        {
            // the floorboard's break turns on the hole's switch 0.5 s later,
            // and the switch (once its flag is set) the hole's use
            var et = Named<EventTriggers>(HoleEnter);
            float open = Time.realtimeSinceStartup + 10f;
            while (Time.realtimeSinceStartup < open && et != null
                && !et.gameObject.activeInHierarchy)
            {
                yield return new WaitForSeconds(0.2f);
            }

            if (et == null || !et.gameObject.activeInHierarchy)
            {
                r.Fail($"no open {HoleEnter} (break the floorboard first): "
                    + $"{HoleState()}; {Where()}");
                yield break;
            }

            string from = D.preset.name;
            string hole = HoleState();
            yield return Walk(et.transform.position, 40f);
            yield return new WaitForSeconds(0.5f);
            AsPlayer(() => et.fireEventTrigger(
                global::EventTrigger.Type.onActivate));
            float until = Time.realtimeSinceStartup + 60f;
            while (Time.realtimeSinceStartup < until && !P.naked)
            {
                yield return new WaitForSeconds(0.2f);
            }

            yield return InPartAfter(from);
            r.Info = $"{hole}; from {from}: {ClothesOf(P)}; {Where()}";
            if (!P.naked || !LibraryOf(P).Contains("Naked"))
            {
                r.Fail($"the hole didn't take our clothes: {r.Info}");
            }
            else if (!D.preset.name.Contains("crater"))
            {
                r.Fail($"the hole didn't take us to the crater: {r.Info}");
            }
        }

        /// <summary>
        /// "epibed-hole-open" (either game): the other player broke both
        /// floorboards; the hole can be gone into here too.
        /// </summary>
        private static IEnumerator BedHoleOpen(string[] a, Result r)
        {
            var et = Named<EventTriggers>(HoleEnter);
            float until = Time.realtimeSinceStartup + 10f;
            while (Time.realtimeSinceStartup < until && et != null
                && !et.gameObject.activeInHierarchy)
            {
                yield return new WaitForSeconds(0.2f);
            }

            r.Info = HoleState();
            if (et == null || !et.gameObject.activeInHierarchy)
            {
                r.Fail($"the hole isn't open here: {r.Info}");
            }
        }

        private static string HoleState()
        {
            var sb = new StringBuilder();
            foreach (var name in new[]
            {
                HoleEnter, HoleEnter + "_msg", HoleEnter + "_switch_1",
                HoleEnter + "_switch_2",
            })
            {
                var t = Named<Transform>(name);
                if (t == null)
                {
                    sb.Append($"{name} gone, ");
                    continue;
                }

                sb.Append($"{name} active {t.gameObject.activeInHierarchy}, ");
            }

            int flag = Singleton<Flags>.Instance.getFlagInt(
                "epilogue_playerCanEnterHole");
            return sb + $"epilogue_playerCanEnterHole {flag}";
        }

        /// Wait (at most 60 s) until we're in a part other than `from`, and
        /// then 6 s more (the hole's removeClothes comes 3 s after).
        private static IEnumerator InPartAfter(string from)
        {
            float until = Time.realtimeSinceStartup + 60f;
            while (Time.realtimeSinceStartup < until
                && !(D.dreaming && !D.switchingDream && D.preset != null
                    && D.preset.name != from))
            {
                yield return new WaitForSeconds(0.5f);
            }

            yield return new WaitForSeconds(6f);
        }

        private static string ClothesOf(Player p) =>
            $"naked {p.naked}, changed clothes {p.changedClothes}, body "
                + LibraryOf(p);

        /// <summary>
        /// "epibed-clothes naked|dressed" (either game): our player, in the
        /// crater after the other player went into the hole (or after our
        /// own), is naked or still dressed (naked: the crater is played
        /// naked, UndressRules).
        /// </summary>
        private static IEnumerator BedClothes(string[] a, Result r)
        {
            bool naked = a.Length > 0 && a[0] == "naked";
            float until = Time.realtimeSinceStartup + 40f;
            while (Time.realtimeSinceStartup < until
                && !(D.preset != null && D.preset.name.Contains("crater")
                    && D.dreaming && !D.switchingDream))
            {
                yield return new WaitForSeconds(0.5f);
            }

            // the hole's removeClothes comes 3 s after, and a player still
            // dressed is undressed 6 s in (UndressRules.HoleDelay)
            yield return new WaitForSeconds(9f);
            r.Info = $"{ClothesOf(P)}; {Where()}";
            bool body = LibraryOf(P).Contains("Naked");
            if (!D.preset.name.Contains("crater"))
            {
                r.Fail($"not in the crater: {r.Info}");
            }
            else if (P.naked != naked || body != naked)
            {
                r.Fail(r.Info);
            }
        }

        /// <summary>
        /// "epibed-free" (either game): in the crater, our player can walk
        /// (nothing Player.ProcessMovement checks holds it), whichever player
        /// went into the hole.
        /// </summary>
        private static IEnumerator BedFree(string[] a, Result r)
        {
            float until = Time.realtimeSinceStartup + 30f;
            while (Time.realtimeSinceStartup < until && !CanWalk(P))
            {
                yield return new WaitForSeconds(0.5f);
            }

            r.Info = $"{WalkState(P)}; {ClothesOf(P)}; {Where()}";
            if (!CanWalk(P))
            {
                r.Fail($"our player can't walk: {r.Info}");
            }
        }

        /// The crater's clips the player's body needs (the crawl after the
        /// first death, the deaths).
        private static readonly string[] CraterClips =
        {
            "CrawlStart", "CrawlIdle", "CrawlWalk", "CrawlRotateLeft",
            "CrawlRotateRight", "Death1", "Idle", "Walk", "Fight",
            "GetUpFromBed",
        };

        /// <summary>
        /// "epibed-clips" (either game): which of the crater's clips our
        /// body's animation library has (info only).
        /// </summary>
        private static IEnumerator BedClips(string[] a, Result r)
        {
            var lib = P.torsoAnimator.Library;
            var sb = new StringBuilder(LibraryOf(P) + ":");
            foreach (string name in CraterClips)
            {
                string mark = "-";
                if (lib.GetClipByName(name) != null)
                {
                    mark = "+";
                }

                sb.Append(' ').Append(mark).Append(name);
            }

            r.Info = sb.ToString();
            yield break;
        }

        /// What Player.ProcessMovement checks before it moves the player.
        private static bool CanWalk(Player p)
        {
            return !Core.forbidInputs && !p.performingAction && !p.inMenu()
                && !p.immobilised && !p.placingItem && !p.crafting
                && !p.disarmingTrap && !p.constructing && !p.dying
                && !p.endingDragging && !p.dodging;
        }

        private static string WalkState(Player p)
        {
            string clip = "none";
            if (p.torsoAnimator != null && p.torsoAnimator.CurrentClip != null)
            {
                clip = p.torsoAnimator.CurrentClip.name;
            }

            return $"forbidInputs {Core.forbidInputs}, performingAction "
                + $"{p.performingAction}, inMenu {p.inMenu()}, immobilised "
                + $"{p.immobilised}, dying {p.dying}, crawling "
                + $"{p.crawling}, inDialogue {p.inDialogue}, clip {clip}, "
                + $"playing {p.torsoAnimator.Playing}, timeScale "
                + $"{Time.timeScale:0.##}";
        }

        /// <summary>
        /// "epibed-puppet naked|dressed" (either game): the other player's
        /// puppet is naked (they went into the hole) or dressed.
        /// </summary>
        private static IEnumerator BedPuppet(string[] a, Result r)
        {
            bool naked = a.Length > 0 && a[0] == "naked";
            string seen = "no puppet";
            float until = Time.realtimeSinceStartup + 8f;
            while (Time.realtimeSinceStartup < until)
            {
                seen = PuppetLibrary();
                if (seen.Contains("Naked") == naked && seen != "no puppet")
                {
                    break;
                }

                yield return new WaitForSeconds(0.2f);
            }

            r.Info = $"the puppet's body: {seen}";
            if (seen.Contains("Naked") != naked || seen == "no puppet")
            {
                r.Fail(r.Info);
            }
        }

        /// <summary>
        /// "epibed-sleep" (either game): our player lies down in the bed as
        /// its dialogue does (DialogueWindow: the lieDown board's
        /// fireWorldEvent player_lieDown, then the dialogue is marked shown).
        /// The sleep's cutscene must start here.
        /// </summary>
        private static IEnumerator BedSleep(string[] a, Result r)
        {
            CharacterDialogue.Dialogue found = null;
            Outcome outcome = null;
            foreach (var cd in Singleton<Flags>.Instance.dialogues)
            {
                if (cd == null || found != null)
                {
                    continue;
                }

                foreach (var dl in cd.dialogues)
                {
                    var o = EventOutcome(dl, LieDownEvent);
                    if (o != null)
                    {
                        found = dl;
                        outcome = o;
                        break;
                    }
                }
            }

            NPC bed = null;
            foreach (var n in D.dreamLocation.GetComponentsInChildren<NPC>())
            {
                if (n.name.ToLowerInvariant() == "bed_npc")
                {
                    bed = n;
                }
            }

            if (found == null || bed == null)
            {
                r.Fail($"no bed or no dialogue fires {LieDownEvent}: "
                    + Where());
                yield break;
            }

            yield return Walk(bed.transform.position, 80f);
            string what = $"{found.name} alreadyShown {found.alreadyShown}";
            AsPlayer(() => Singleton<Events>.Instance.fireWorldEvent(
                outcome.Value));
            found.alreadyShown = true;
            yield return SleepStarted();
            r.Info = $"{what}; {SleepState()}";
            if (!Singleton<Controller>.Instance.playingCutscene)
            {
                r.Fail($"the sleep's cutscene didn't start: {r.Info}");
            }
        }

        private static Outcome EventOutcome(
            CharacterDialogue.Dialogue dl,
            string name)
        {
            if (dl == null)
            {
                return null;
            }

            foreach (var b in dl.boards)
            {
                if (b == null || b.outcomes == null)
                {
                    continue;
                }

                foreach (var o in b.outcomes)
                {
                    if (o != null && o.type == Outcome.Type.fireWorldEvent
                        && o.Value == name)
                    {
                        return o;
                    }
                }
            }

            return null;
        }

        /// Wait (at most 30 s) for a cutscene to play in our game.
        private static IEnumerator SleepStarted()
        {
            float until = Time.realtimeSinceStartup + 30f;
            while (Time.realtimeSinceStartup < until
                && !Singleton<Controller>.Instance.playingCutscene)
            {
                yield return new WaitForSeconds(0.2f);
            }
        }

        private static string SleepState()
        {
            var c = Singleton<Controller>.Instance;
            string scene = "none";
            if (c.currentCutsceneManager != null)
            {
                scene = c.currentCutsceneManager.name;
            }

            return $"cutscene {c.playingCutscene} ({scene}), inputs "
                + $"forbidden {Core.forbidInputs}; {Where()}";
        }

        /// <summary>
        /// "epibed-ending" (either game): the other player lay down in the
        /// bed; the sleep's cutscene plays in our game too (the ending is
        /// everyone's).
        /// </summary>
        private static IEnumerator BedEnding(string[] a, Result r)
        {
            yield return SleepStarted();
            r.Info = SleepState();
            if (!Singleton<Controller>.Instance.playingCutscene)
            {
                r.Fail($"no sleep's cutscene here: {r.Info}");
            }
        }

        /// <summary>
        /// "epibed-outcomes" (host): the outcomes screen comes by itself at
        /// the sleep's end (never turned on by the test), then each is skipped
        /// until its goToCredits loads the credits ("epilogue-outcomes").
        /// </summary>
        private static IEnumerator BedOutcomes(string[] a, Result r)
        {
            float until = Time.realtimeSinceStartup + 150f;
            while (Time.realtimeSinceStartup < until
                && Object.FindObjectOfType<EpilogueOutcomes>() == null)
            {
                yield return new WaitForSeconds(0.5f);
            }

            if (Object.FindObjectOfType<EpilogueOutcomes>() == null)
            {
                r.Fail($"no outcomes screen after the sleep: {SleepState()}");
                yield break;
            }

            yield return Outcomes(a, r);
        }

        /// <summary>
        /// "epibed-dump": log every dialogue outcome that sends a world event,
        /// with its owner, and the part's NPCs.
        /// </summary>
        private static IEnumerator BedDump(string[] a, Result r)
        {
            var sb = new StringBuilder();
            foreach (var cd in Singleton<Flags>.Instance.dialogues)
            {
                if (cd == null)
                {
                    continue;
                }

                foreach (var dl in cd.dialogues)
                {
                    AppendOutcomes(sb, cd, dl);
                }
            }

            foreach (var n in Resources.FindObjectsOfTypeAll<NPC>())
            {
                if (n.gameObject.scene.IsValid())
                {
                    sb.Append($"\nnpc {n.name} at {Fmt(n.transform.position)} "
                        + $"active={n.gameObject.activeInHierarchy} dialogue "
                        + $"{n.characterDialogue != null}");
                }
            }

            Plugin.Log.LogInfo($"[map] epibed-dump in {Where()}" + sb);
            r.Info = "dumped";
            yield break;
        }

        private static void AppendOutcomes(
            StringBuilder sb,
            CharacterDialogue cd,
            CharacterDialogue.Dialogue dl)
        {
            if (dl == null)
            {
                return;
            }

            foreach (var b in dl.boards)
            {
                if (b == null || b.outcomes == null)
                {
                    continue;
                }

                foreach (var o in b.outcomes)
                {
                    if (o != null && o.type == Outcome.Type.fireWorldEvent)
                    {
                        sb.Append($"\n{cd.name}/{dl.name} shown "
                            + $"{dl.alreadyShown}: {o.type} '{o.Value}'");
                    }
                }
            }
        }
    }
}
