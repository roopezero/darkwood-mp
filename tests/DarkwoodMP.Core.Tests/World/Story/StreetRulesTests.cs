using DarkwoodMP.World.Story;

namespace DarkwoodMP.Tests.World.Story
{
    public class StreetRulesTests
    {
        /// E_gora_epilog1a: P2 (below, at -3628) goes above P1 (at 0).
        static readonly StreetMoveFacts P2Up = new StreetMoveFacts
        {
            Blocks = new[]
            {
                new StreetBlock
                {
                    Name = "P2",
                    At = new Vec2(0f, -3628f),
                    Moves = true,
                },
                new StreetBlock { Name = "P1", At = new Vec2(0f, 0f) },
            },
            Players = new[] { new Vec2(-8270f, 900f) },
        };

        public class MayMove
        {
            [Fact]
            public void Allows_a_move_of_the_block_nobody_is_on()
            {
                var verdict = StreetRules.MayMove(P2Up);

                verdict.ShouldBe(Verdict.Allow);
            }

            [Fact]
            public void Refuses_a_move_of_the_block_another_player_is_on()
            {
                var facts = P2Up with
                {
                    Players = new[]
                    {
                        new Vec2(-8270f, 900f),
                        new Vec2(-8270f, -2500f),
                    },
                };

                var verdict = StreetRules.MayMove(facts);

                verdict.Reason.ShouldBe(Refusal.PlayerOnBlock);
                verdict.Detail.ShouldBe("P2");
            }

            [Fact]
            public void Leaves_out_a_player_who_isnt_on_the_street()
            {
                // a joiner still loading: its stand-in is in the world
                var facts = P2Up with
                {
                    Players = new[]
                    {
                        new Vec2(-8270f, 900f),
                        new Vec2(0f, -80000f),
                    },
                };

                var verdict = StreetRules.MayMove(facts);

                verdict.ShouldBe(Verdict.Allow);
            }

            [Fact]
            public void Allows_a_block_that_stays_where_it_stands()
            {
                var facts = P2Up with
                {
                    Blocks = new[]
                    {
                        new StreetBlock
                        {
                            Name = "P2",
                            At = new Vec2(0f, 3628f),
                        },
                        new StreetBlock { Name = "P1", At = new Vec2(0f, 0f) },
                    },
                    Players = new[] { new Vec2(0f, 3000f) },
                };

                var verdict = StreetRules.MayMove(facts);

                verdict.ShouldBe(Verdict.Allow);
            }

            [Fact]
            public void Allows_an_event_that_moves_no_block()
            {
                var facts = new StreetMoveFacts
                {
                    Players = new[] { new Vec2(0f, 0f) },
                };

                var verdict = StreetRules.MayMove(facts);

                verdict.ShouldBe(Verdict.Allow);
            }
        }
    }
}
