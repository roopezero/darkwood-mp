namespace DarkwoodMP.World.Story
{
    /// One piece of an epilogue part (a direct child of its location) that
    /// a step of a looping street's trigger moves or puts another piece
    /// next to (StreetRules.MayMove): its name, where it stands, and
    /// whether the step really moves it.
    public readonly struct StreetBlock
    {
        public string Name { get; init; }

        /// Where it stands now (x and z, in the world).
        public Vec2 At { get; init; }

        /// The step takes it somewhere else (not where it stands already).
        public bool Moves { get; init; }
    }
}
