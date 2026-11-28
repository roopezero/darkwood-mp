namespace DarkwoodMP.World.Story
{
    /// Someone else set the Being on fire (EpilogueSync.Burned).
    public readonly struct BurnFacts
    {
        /// These events were shared already (EpilogueSync._burnsShared).
        public bool Shared { get; init; }

        /// The events' name, as the step's value had it.
        public string Name { get; init; }

        /// A GameEvents of that name is in our game, inactive ones too.
        public bool Found { get; init; }

        /// Its fired.
        public bool Fired { get; init; }

        /// Its multipleFire.
        public bool Multiple { get; init; }
    }
}
