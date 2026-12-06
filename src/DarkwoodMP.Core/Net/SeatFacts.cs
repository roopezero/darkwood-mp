namespace DarkwoodMP.Net
{
    /// How many places a host's game has taken, for a Hello (Session's
    /// Hello handler).
    public readonly struct SeatFacts
    {
        /// Everyone playing, the host included (Session.PlayerCount).
        public int Playing { get; init; }

        /// Those let in by Hello but still getting the world, not yet
        /// playing (Session's joining list).
        public int Joining { get; init; }

        /// The peer saying Hello is one of those joining: its place is
        /// taken already.
        public bool AlreadyJoining { get; init; }

        /// Most players at once, the host included (Backend.MaxPlayers).
        public int Most { get; init; }
    }
}
