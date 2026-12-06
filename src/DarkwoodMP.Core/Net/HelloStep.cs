namespace DarkwoodMP.Net
{
    /// What the host does with a Hello, before checking what it says.
    public enum HelloStep : byte
    {
        /// The usual handshake: the peer isn't in yet (a first Hello, or
        /// one sent again while it gets the host's world).
        Handshake,

        /// The peer is in, and its id can belong to a new connection (over
        /// Steam a player's id stays the same when they leave and join
        /// again, and the new Hello can come before the lobby says they
        /// left): drop the old one and do the handshake.
        JoinAnew,

        /// The peer is in on this same connection: a client sends Hello
        /// only until it's let in, so log it and leave the player be.
        Ignore,
    }
}
