namespace DarkwoodMP.Net
{
    /// The host's decisions about a Hello that aren't about what it says
    /// (Session's Hello handler).
    public static class HelloRules
    {
        /// Bytes of the world hash at the end of a Hello.
        public const int WorldHashSize = 32;

        /// What to do with a Hello from a peer: the handshake, unless it's
        /// in already. Then it's a new connection only where ids outlive
        /// connections (Steam); otherwise a repeat to ignore, so the others
        /// aren't told it left and joined again.
        public static HelloStep Step(bool welcomed, bool idsOutlive)
        {
            if (!welcomed)
            {
                return HelloStep.Handshake;
            }

            if (idsOutlive)
            {
                return HelloStep.JoinAnew;
            }

            return HelloStep.Ignore;
        }

        /// Whether no place is left for the peer: those playing and those
        /// still joining both count, the peer itself once at most.
        public static bool IsFull(in SeatFacts seats)
        {
            int taken = seats.Playing + seats.Joining;
            if (seats.AlreadyJoining)
            {
                taken--;
            }

            return taken >= seats.Most;
        }
    }
}
