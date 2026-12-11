using System;

namespace DarkwoodMP.World.Story
{
    /// <summary>
    /// The epilogue's crater is played naked. Alone, a player gets there only
    /// through the flat's hole, whose use takes the clothes 3 s after the
    /// part starts (special_removeClothes). In co-op one player's hole takes
    /// everyone to the crater, and a player still in the flat's formal
    /// clothes landed there with a body (PlayerEpilogueAnims) that has no
    /// walk, crawl, death or fight clips: they stood still for good, never
    /// crawled after the fire's first death, and so never died, and the
    /// pan and the credits went on without them. So whoever is still
    /// dressed there is undressed, as the hole does.
    /// </summary>
    public static class UndressRules
    {
        /// The parts after the hole, where the player is naked.
        public static readonly string[] NakedParts =
        {
            "epilog_part2_crater",
            "epilog_part1c_room_dream_returnFromCrater",
        };

        /// How long to leave a part to the hole's own removeClothes (3 s
        /// after the part starts), which flips the clothes: undressing
        /// before it would have it dress the player again.
        public static readonly Seconds HoleDelay = new Seconds(6f);

        /// Whether our player's clothes are taken now.
        public static bool TakesClothes(in UndressFacts facts)
        {
            return facts.InSession
                && !facts.Naked
                && facts.InPart > HoleDelay
                && Array.IndexOf(NakedParts, facts.Part) >= 0;
        }
    }
}
