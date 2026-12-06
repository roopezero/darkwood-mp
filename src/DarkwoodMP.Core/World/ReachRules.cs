namespace DarkwoodMP.World
{
    /// How far from a thing a player may be to act on it. The limits many
    /// subsystems share (the plugin's WorldActions.Reach and ShotReach) and
    /// the host's two checks of a player's reach (Authority.InReach and
    /// Authority.Near). Distances are on the ground plane.
    public static class ReachRules
    {
        /// How far from a thing a player may be to act on it (generous:
        /// positions arrive a little late).
        public const float Reach = 600f;

        /// How far a player may be from what they shot (the game's shots
        /// reach 1000 px), with the same margin.
        public const float ShotReach = 1200f;

        /// Host, in a request's handler: refuse it when the requesting
        /// player is further than the reach from the target. Allowed when
        /// no request is being handled, or its player has no stand-in yet.
        /// The nearer of the stand-in and the accepted position counts.
        public static Verdict InReach(in ReachFacts reach)
        {
            if (!reach.Handling || !reach.Known)
            {
                return Verdict.Allow;
            }

            float d = Away(reach.StandIn, reach);
            if (d > reach.Reach && reach.Checked)
            {
                d = Min(d, Away(reach.Accepted, reach));
            }

            if (d <= reach.Reach)
            {
                return Verdict.Allow;
            }

            var detail = Refusals.Detail(
                d.ToString("0"),
                reach.Reach.ToString("0"),
                reach.What);
            return Verdict.Refuse(Refusal.OutOfReach, detail);
        }

        /// Host: whether a player's stand-in is within the reach of the
        /// target. True when it has none. Looks at Known, StandIn, Target
        /// and Reach only: no request, no accepted position.
        public static bool Near(in ReachFacts reach)
        {
            if (!reach.Known)
            {
                return true;
            }

            return Away(reach.StandIn, reach) <= reach.Reach;
        }

        /// How far a player at p is from the thing: from its spot, or from
        /// the nearest edge of the area it spreads over (none inside it).
        public static float Away(Vec2 p, in ReachFacts reach)
        {
            float dx = Outside(p.X - reach.Target.X, reach.Spread.X);
            float dz = Outside(p.Z - reach.Target.Z, reach.Spread.Z);
            return (float)System.Math.Sqrt(dx * dx + dz * dz);
        }

        /// How far an offset d goes past half a size spread (0 within it).
        static float Outside(float d, float spread)
        {
            if (d < 0f)
            {
                d = -d;
            }

            if (d <= spread)
            {
                return 0f;
            }

            return d - spread;
        }

        /// As Mathf.Min: b unless a is smaller.
        static float Min(float a, float b)
        {
            if (a < b)
            {
                return a;
            }

            return b;
        }
    }
}
