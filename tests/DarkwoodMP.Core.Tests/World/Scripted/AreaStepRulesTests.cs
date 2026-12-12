using DarkwoodMP.World.Scripted;

namespace DarkwoodMP.Tests.World.Scripted
{
    public class AreaStepRulesTests
    {
        /// A step in a walk-in area trigger's events, of no special kind.
        static readonly AreaStepFacts InArea = new AreaStepFacts
        {
            InAreaEvents = true,
        };

        public class IsWalkersOwn
        {
            [Fact]
            public void Keeps_a_colour_fade_for_the_walker()
            {
                var step = InArea with { Look = true };

                AreaStepRules.IsWalkersOwn(step).ShouldBeTrue();
            }

            [Fact]
            public void Keeps_a_floor_swap_for_the_walker()
            {
                var step = InArea with { ShowsOrHides = true };

                AreaStepRules.IsWalkersOwn(step).ShouldBeTrue();
            }

            [Fact]
            public void Shares_showing_characters()
            {
                var step = InArea with
                {
                    ShowsOrHides = true,
                    ShowsCharacter = true,
                };

                AreaStepRules.IsWalkersOwn(step).ShouldBeFalse();
            }

            [Fact]
            public void Shares_other_steps()
            {
                AreaStepRules.IsWalkersOwn(InArea).ShouldBeFalse();
            }

            [Fact]
            public void Shares_a_swap_outside_walk_in_areas()
            {
                var step = new AreaStepFacts { ShowsOrHides = true };

                AreaStepRules.IsWalkersOwn(step).ShouldBeFalse();
            }
        }
    }
}
