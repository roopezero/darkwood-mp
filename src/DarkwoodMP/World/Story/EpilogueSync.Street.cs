using System.Collections.Generic;
using DarkwoodMP.Combat;
using UnityEngine;

namespace DarkwoodMP.World.Story
{
    /// <summary>
    /// The first part's looping street (StreetRules): its triggers' moves
    /// are shared scripted events (ScriptedEvents), the host's to decide.
    /// The host doesn't make a move, its own player's or a joiner's, that
    /// would take a block from under another player.
    /// </summary>
    internal sealed partial class EpilogueSync
    {
        /// <summary>
        /// Host: whether ge's moves may happen now. Allowed for anything
        /// that isn't a move of a whole piece of the epilogue part we're in.
        /// </summary>
        internal Verdict StreetMove(GameEvents ge)
        {
            Location loc = PartLocation();
            if (!Playing || loc == null || ge == null
                || !ge.transform.IsChildOf(loc.transform))
            {
                return Verdict.Allow;
            }

            return StreetRules.MayMove(StreetFactsOf(loc, ge));
        }

        /// The only code reading a street move: the pieces its steps move
        /// or put others next to, and where the players stand.
        private static StreetMoveFacts StreetFactsOf(
            Location loc, GameEvents ge)
        {
            var blocks = new List<StreetBlock>();
            foreach (var e in ge.events)
            {
                if (e == null || e.type != GameEvent.Type.teleportObjects
                    || e.targetTransform == null)
                {
                    continue;
                }

                Vector3 to = e.targetTransform.position;
                foreach (var go in e.targetGameObjects)
                {
                    if (go == null || go.transform.parent != loc.transform)
                    {
                        continue;
                    }

                    Vector3 at = go.transform.position;
                    blocks.Add(new StreetBlock
                    {
                        Name = go.name,
                        At = new Vec2(at.x, at.z),
                        Moves = Vec2.Distance(
                            new Vec2(at.x, at.z),
                            new Vec2(to.x, to.z)) > PartLayout.Near,
                    });
                }

                Transform next = PieceOf(loc, e.targetTransform);
                if (next != null)
                {
                    Vector3 at = next.position;
                    blocks.Add(new StreetBlock
                    {
                        Name = next.name,
                        At = new Vec2(at.x, at.z),
                    });
                }
            }

            return new StreetMoveFacts
            {
                Blocks = blocks,
                Players = PlayerSpots(),
            };
        }

        /// The direct child of the location that t is in (null: none).
        private static Transform PieceOf(Location loc, Transform t)
        {
            while (t != null && t.parent != loc.transform)
            {
                t = t.parent;
            }

            return t;
        }

        /// Where our player and every joiner's stand-in are.
        private static List<Vec2> PlayerSpots()
        {
            var spots = new List<Vec2>();
            var p = Player.Instance;
            if (p != null)
            {
                Vector3 at = p.transform.position;
                spots.Add(new Vec2(at.x, at.z));
            }

            foreach (NetPlayerProxy proxy in NetPlayerProxy.All.Values)
            {
                if (proxy != null)
                {
                    Vector3 at = proxy.transform.position;
                    spots.Add(new Vec2(at.x, at.z));
                }
            }

            return spots;
        }
    }
}
