using UnityEngine;

namespace DarkwoodMP.World.Story
{
    /// <summary>
    /// The crater after the flat's hole is played naked (UndressRules): a
    /// player another player's hole brought there still dressed is
    /// undressed, as the hole does.
    /// </summary>
    internal sealed partial class EpilogueSync
    {
        /// The part our player was last seen in, and since when.
        private string _partSeen;

        private float _partSince;

        /// <summary>
        /// Each frame (Update): our player, still dressed in a part after
        /// the hole, is undressed.
        /// </summary>
        private void Undress()
        {
            var p = Player.Instance;
            if (p == null)
            {
                return;
            }

            string part = PartName();
            float now = Time.realtimeSinceStartup;
            if (part != _partSeen)
            {
                _partSeen = part;
                _partSince = now;
            }

            var facts = new UndressFacts
            {
                InSession = S != null && S.Active,
                Part = part,
                Naked = p.naked,
                InPart = new Seconds(now - _partSince),
            };

            if (!UndressRules.TakesClothes(facts))
            {
                return;
            }

            Plugin.Log.LogInfo(
                $"[epilogue] our player is still dressed in {part} (another "
                    + "player's hole brought us here): undressed, as the hole "
                    + "does");
            p.special_removeClothes();
        }
    }
}
