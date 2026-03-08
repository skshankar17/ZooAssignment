using ZooAssignment.Implement;

namespace ZooAssignment.Tests
{
    public class UnitTest1
    {
        [Fact]
        public void CalculateFeedingCost_CostIsNotZero()
        {
            // Arrange
            var zooService = new ZooService();

            // Act
            var res = zooService.FindAnimalFeedingCost();

            // Assert
            Assert.True(res.First().Cost > 0);
        }
        [Theory]
        [InlineData("Lion", 160)]
        [InlineData("Giraffe", 120)]
        [InlineData("Piranha", 2)]
        public void CalculateFeedingCost_VerifySpeciesCost(string species, double weight)
        {
            // Arrange
            var zooService = new ZooService();

            // Act
            var cost = zooService.CalculateCost(species, weight);

            // Assert
            Assert.True(cost > 0);
        }
    }
}
