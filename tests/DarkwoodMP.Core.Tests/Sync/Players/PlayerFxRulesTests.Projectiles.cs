using DarkwoodMP.Sync.Players;

namespace DarkwoodMP.Tests.Sync.Players
{
    public partial class PlayerFxRulesTests
    {
        public class ProjectilesShown
        {
            [Fact]
            public void Shows_as_many_as_were_sent()
            {
                PlayerFxRules.ProjectilesShown(true, 3).ShouldBe(3);
            }

            [Fact]
            public void Caps_too_many()
            {
                var shown = PlayerFxRules.ProjectilesShown(true, 200);

                shown.ShouldBe(PlayerFxRules.MaxProjectiles);
            }

            [Fact]
            public void Shows_none_without_an_item()
            {
                PlayerFxRules.ProjectilesShown(false, 3).ShouldBe(0);
            }
        }

        public class SpreadShown
        {
            [Fact]
            public void Keeps_a_plausible_spread()
            {
                PlayerFxRules.SpreadShown(5f).ShouldBe(5f);
            }

            [Theory]
            [InlineData(-1f, 0f)]
            [InlineData(float.NaN, 0f)]
            [InlineData(500f, PlayerFxRules.MaxSpread)]
            public void Clamps_a_bad_spread(float sent, float shown)
            {
                PlayerFxRules.SpreadShown(sent).ShouldBe(shown);
            }
        }
    }
}
