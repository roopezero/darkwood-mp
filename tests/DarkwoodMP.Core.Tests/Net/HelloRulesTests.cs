using DarkwoodMP.Net;

namespace DarkwoodMP.Tests.Net
{
    public class HelloRulesTests
    {
        /// A host of four with itself and one other playing.
        static readonly SeatFacts TwoOfFour = new SeatFacts
        {
            Playing = 2,
            Most = 4,
        };

        public class Step
        {
            [Fact]
            public void Shakes_hands_with_a_peer_not_in_yet()
            {
                var step = HelloRules.Step(false, false);

                step.ShouldBe(HelloStep.Handshake);
            }

            [Fact]
            public void Joins_anew_a_peer_in_already_where_ids_outlive()
            {
                var step = HelloRules.Step(true, true);

                step.ShouldBe(HelloStep.JoinAnew);
            }

            [Fact]
            public void Ignores_a_peer_in_already_on_its_own_connection()
            {
                var step = HelloRules.Step(true, false);

                step.ShouldBe(HelloStep.Ignore);
            }
        }

        public class IsFull
        {
            [Fact]
            public void Leaves_room_under_the_most()
            {
                HelloRules.IsFull(TwoOfFour).ShouldBeFalse();
            }

            [Fact]
            public void Counts_those_still_joining()
            {
                var seats = TwoOfFour with { Joining = 2 };

                HelloRules.IsFull(seats).ShouldBeTrue();
            }

            [Fact]
            public void Counts_a_joiner_saying_hello_again_once()
            {
                var seats = TwoOfFour with
                {
                    Joining = 2,
                    AlreadyJoining = true,
                };

                HelloRules.IsFull(seats).ShouldBeFalse();
            }

            [Fact]
            public void Refuses_when_those_playing_fill_it()
            {
                var seats = TwoOfFour with { Playing = 4 };

                HelloRules.IsFull(seats).ShouldBeTrue();
            }
        }
    }
}
