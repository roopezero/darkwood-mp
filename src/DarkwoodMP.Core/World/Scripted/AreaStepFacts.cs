namespace DarkwoodMP.World.Scripted
{
    /// One step of a scripted event, as AreaStepRules sees it (the
    /// plugin's EventParts.IsAreaLook).
    public readonly struct AreaStepFacts
    {
        /// The step is in events that an area trigger runs each time a
        /// player walks in or out, or in events those chain to (fireEvent).
        public bool InAreaEvents { get; init; }

        /// It only changes how the place looks or sounds: a colour fade,
        /// particles, a sound, or a particle system switched on or off.
        public bool Look { get; init; }

        /// It shows or hides objects (a gameObject step that sets them
        /// active or switches their renderers).
        public bool ShowsOrHides { get; init; }

        /// One of the objects it shows or hides is itself a character (not
        /// one inside a floor it swaps: a floor's own characters are the
        /// host's either way, and a joiner's copies stay frozen).
        public bool ShowsCharacter { get; init; }
    }
}
