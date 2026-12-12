using UnityEngine;

namespace DarkwoodMP.World.Story
{
    /// <summary>
    /// A new game started at the epilogue (Start Game's "Start at:
    /// Epilogue"), for trying the ending together without playing the whole
    /// game. The game builds chapter 1's world with the prologue skipped,
    /// and its SaveBook record is marked. Where the game would lift the
    /// loading screen and show chapter 1 (WorldGenerator.tweenLoading),
    /// BeforeReveal covers the screen in black and skips chapter 1's title,
    /// and AfterReveal sets the chosen story flags (the Talking Tree burned
    /// or not) and runs the game's own last step, startDream into the
    /// epilogue, which lifts the black as its first part starts. So the
    /// chapter 1 world is never seen. The game saves on its way into the
    /// first part, so continuing that save goes back into the epilogue by
    /// itself. Hosting starts once the epilogue plays, and the others join
    /// it there (EpilogueSync's late join). Rules: EpilogueStartRules.
    /// </summary>
    internal sealed class EpilogueStart
    {
        /// tweenLoading is running for an epilogue start.
        private bool _starting;

        /// That load is a new game's: the game's reveal of a new game (the
        /// chapter's title, then the world) is skipped, and the loading
        /// screen is lifted here.
        private bool _fresh;

        /// The last epilogue start in this process ran as a loading ended,
        /// behind the black (the map test checks it).
        public bool StartedAtLoad { get; private set; }

        /// Whether the epilogue may start now, or why not.
        public Verdict MayStart() => EpilogueStartRules.MayStart(FactsOf());

        /// <summary>
        /// Before WorldGenerator.tweenLoading: for a game started at the
        /// epilogue, black over everything, and Core.loadedGame held true
        /// through it so it wakes the player up as for a loaded save,
        /// without chapter 1's title and fade in.
        /// </summary>
        public void BeforeReveal()
        {
            _starting = !MayStart().Refused;
            if (!_starting)
            {
                return;
            }

            _fresh = !Core.loadedGame && !Core.loadingGame;
            GameObject black = Singleton<UI>.Instance.blackScreenTop;
            black.SetActive(true);
            black.GetComponent<tk2dSprite>().color = Color.black;
            if (_fresh)
            {
                Core.loadedGame = true;
            }
        }

        /// After WorldGenerator.tweenLoading: the epilogue starts.
        public void AfterReveal()
        {
            if (!_starting)
            {
                return;
            }

            _starting = false;
            if (_fresh)
            {
                Core.loadedGame = false;
                Singleton<WorldGenerator>.Instance.hideLoadingScreen();
            }

            StartedAtLoad = !Start().Refused;
        }

        /// Sets the flags and runs the step, if it may.
        public Verdict Start()
        {
            Verdict verdict = MayStart();
            if (verdict.Refused)
            {
                Plugin.Log.LogInfo(
                    "[epilogue start] can't start: "
                        + Refusals.Text(verdict));
                return verdict;
            }

            int slot = Core.currentProfile.id;
            TreeFate tree = SaveBook.TreeAt(slot);
            var flags = Singleton<Flags>.Instance;
            foreach (string name in EpilogueStartRules.Flags(tree))
            {
                flags.setFlag(name, activeModifier: true);
            }

            CoopSession coop = Coop.Current;
            int joiners = 0;
            if (coop != null)
            {
                coop.Story.FlushNow();
                joiners = coop.Net.Peers.Count;
            }

            Plugin.Log.LogInfo(
                $"[epilogue start] starting the epilogue (the Tree {tree}, "
                    + $"{joiners} joiners)");
            GameEvent step = Chapters.StepFor(StoryKind.Epilogue, 0);
            Singleton<Controller>.Instance.StartCoroutine(
                step.fire(Player.Instance.gameObject));
            return verdict;
        }

        private EpilogueStartFacts FactsOf()
        {
            bool built = WorldShare.InWorld && Core.worldGenFinished();
            bool atEpilogue = false;
            if (Core.currentProfile != null && built)
            {
                atEpilogue = SaveBook.AtEpilogue(Core.currentProfile.id);
            }

            var session = Plugin.Instance.Host.Session;
            Dreams dreams = Singleton<Dreams>.Instance;
            bool dreaming = false;
            if (dreams != null)
            {
                dreaming = dreams.dreaming || dreams.wantToDream;
            }

            bool inEpilogue = false;
            if (Player.Instance != null)
            {
                inEpilogue = Player.Instance.inEpilogue;
            }

            CoopSession coop = Coop.Current;
            if (coop != null && coop.Epilogue.Playing)
            {
                inEpilogue = true;
            }

            return new EpilogueStartFacts
            {
                AtEpilogue = atEpilogue,
                Joiner = session.IsClient,
                InWorld = built,
                Dreaming = dreaming,
                InEpilogue = inEpilogue,
            };
        }
    }
}
