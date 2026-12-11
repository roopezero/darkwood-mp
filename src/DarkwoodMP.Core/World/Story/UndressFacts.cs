namespace DarkwoodMP.World.Story
{
    /// Our player in a part of the epilogue (EpilogueSync.Undress).
    public readonly struct UndressFacts
    {
        /// A session is set and connected.
        public bool InSession { get; init; }

        /// The part we're dreaming (Dreams.preset's name; null: none).
        public string Part { get; init; }

        /// Our player is naked (Player.naked).
        public bool Naked { get; init; }

        /// How long our player has been in this part.
        public Seconds InPart { get; init; }
    }
}
