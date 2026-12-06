using System.Collections.Generic;

namespace DarkwoodMP.World.Story
{
    /// A looping street's move, as the host is about to make it or a joiner
    /// asks for it (StreetRules.MayMove).
    public readonly struct StreetMoveFacts
    {
        /// The blocks the move's steps name: the ones they move and the
        /// ones they put them next to. None: the event moves no block.
        public IReadOnlyList<StreetBlock> Blocks { get; init; }

        /// Where every player stands (x and z, in the world): the host's
        /// own and each joiner's stand-in.
        public IReadOnlyList<Vec2> Players { get; init; }
    }
}
