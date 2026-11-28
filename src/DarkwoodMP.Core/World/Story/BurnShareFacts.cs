namespace DarkwoodMP.World.Story
{
    /// GameEvents.fire has run in our game (EpilogueSync.EventsFired).
    public readonly struct BurnShareFacts
    {
        /// EpilogueSync.Playing.
        public bool Playing { get; init; }

        /// These events were shared already (EpilogueSync._burnsShared).
        public bool Shared { get; init; }

        /// The events' name; null with no events.
        public string Name { get; init; }

        /// Coop.Guards.Replaying: another game's change being applied.
        public bool Replaying { get; init; }

        /// A session is set and Active.
        public bool InSession { get; init; }
    }
}
