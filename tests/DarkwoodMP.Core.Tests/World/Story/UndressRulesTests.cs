using DarkwoodMP.World.Story;
using Shouldly;
using Xunit;

namespace DarkwoodMP.Tests.World.Story
{
    public class UndressRulesTests
    {
        /// Dressed in the crater, in a session, long after the part began.
        static readonly UndressFacts Dressed = new UndressFacts
        {
            InSession = true,
            Part = "epilog_part2_crater",
            Naked = false,
            InPart = new Seconds(10f),
        };

        public class TakesClothes
        {
            [Fact]
            public void Takes_a_dressed_players_clothes_in_the_crater()
            {
                UndressRules.TakesClothes(Dressed).ShouldBeTrue();
            }

            [Fact]
            public void Takes_them_back_in_the_room_after_the_crater()
            {
                var facts = Dressed with
                {
                    Part = "epilog_part1c_room_dream_returnFromCrater",
                };

                UndressRules.TakesClothes(facts).ShouldBeTrue();
            }

            [Fact]
            public void Leaves_a_naked_player_alone()
            {
                var facts = Dressed with { Naked = true };

                UndressRules.TakesClothes(facts).ShouldBeFalse();
            }

            [Fact]
            public void Waits_for_the_holes_own_undressing()
            {
                var facts = Dressed with { InPart = new Seconds(4f) };

                UndressRules.TakesClothes(facts).ShouldBeFalse();
            }

            [Fact]
            public void Leaves_the_flat_dressed()
            {
                var facts = Dressed with { Part = "epilog_part1c_room_dream" };

                UndressRules.TakesClothes(facts).ShouldBeFalse();
            }

            [Fact]
            public void Leaves_a_game_played_alone_to_the_game()
            {
                var facts = Dressed with { InSession = false };

                UndressRules.TakesClothes(facts).ShouldBeFalse();
            }

            [Fact]
            public void Does_nothing_outside_a_part()
            {
                var facts = Dressed with { Part = null };

                UndressRules.TakesClothes(facts).ShouldBeFalse();
            }
        }
    }
}
