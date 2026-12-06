namespace DarkwoodMP.World.Story
{
    /// <summary>
    /// The epilogue's looping street (its first part) for several players.
    /// The street is two copies of one block of buildings; a trigger in a
    /// block's lower half puts the other block right below it, one in its
    /// upper half right above, so a player walking on never reaches the
    /// end. Each move is shared: the host makes it (or allows a joiner's)
    /// and every game runs it. Alone, the moved block is always the one
    /// the player isn't in; with two players apart, it can be the block
    /// the other player stands in, which would leave them on nothing.
    /// </summary>
    public static class StreetRules
    {
        /// A player further than this from every block isn't on the street
        /// (the blocks are 30000 wide, 3628 long): a joiner whose game
        /// hasn't come into the part yet has its stand-in in the world, far
        /// away, and once kept the host's first move from happening.
        public const float OnStreet = 20000f;

        /// Host: whether a move may happen. Each player on the street is on
        /// the block whose spot they are nearest; a move that takes a block
        /// someone is on somewhere else is refused (the walker goes on when
        /// the other has come along). A move of no block is allowed.
        public static Verdict MayMove(in StreetMoveFacts f)
        {
            if (f.Blocks == null || f.Players == null)
            {
                return Verdict.Allow;
            }

            foreach (var player in f.Players)
            {
                int on = NearestTo(f, player);
                if (on >= 0 && f.Blocks[on].Moves
                    && Vec2.Distance(f.Blocks[on].At, player) <= OnStreet)
                {
                    return Verdict.Refuse(
                        Refusal.PlayerOnBlock, f.Blocks[on].Name);
                }
            }

            return Verdict.Allow;
        }

        /// The index of the block nearest p (-1: none). On equal distance
        /// the first one wins.
        static int NearestTo(in StreetMoveFacts f, Vec2 p)
        {
            int best = -1;
            float bestD = 0f;
            for (int i = 0; i < f.Blocks.Count; i++)
            {
                float d = Vec2.Distance(f.Blocks[i].At, p);
                if (best < 0 || d < bestD)
                {
                    best = i;
                    bestD = d;
                }
            }

            return best;
        }
    }
}
