namespace DarkwoodMP.World.Scripted
{
    /// Which steps of an area trigger that fires each time a player walks
    /// in are that player's own (run only in the walker's game).
    public static class AreaStepRules
    {
        /// <summary>
        /// Whether the step is the walker's own: how the place looks and
        /// sounds, and the objects shown or hidden as a player moves
        /// between a place's floors. The epilogue street's building swaps
        /// its whole ground floor for its cellar as a player takes the
        /// stairs (event_epilog_pietroPiwnica chains to its _podmiana); run
        /// in every game, one player going down hid the ground floor and
        /// showed the cellar, with its darkness around it, for a player out
        /// on the street. A step that shows or hides a character itself
        /// stays shared: the host's enemies are the same in every game.
        /// </summary>
        public static bool IsWalkersOwn(in AreaStepFacts step)
        {
            if (!step.InAreaEvents)
            {
                return false;
            }

            if (step.Look)
            {
                return true;
            }

            return step.ShowsOrHides && !step.ShowsCharacter;
        }
    }
}
