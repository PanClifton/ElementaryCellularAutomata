using ElementaryCellularAutomata.Business.Extensions;
using FluentAssertions;

namespace ElementaryCellularAutomata.Tests.Extensions
{
    public class IntegerExtensionsTests
    {
        [Theory]
        [InlineData(0, "00000000")]
        [InlineData(1, "00000001")]
        [InlineData(42, "00101010")]
        [InlineData(200, "11001000")]
        [InlineData(255, "11111111")]
        public void ToBinaryNumberString_WHenCalled_ShouldReturnExcpected(int value, string expected)
        {
            // act
            var result = value.ToBinaryNumberString();

            // assert
            result.Should().Be(expected);
        }
    }
}
