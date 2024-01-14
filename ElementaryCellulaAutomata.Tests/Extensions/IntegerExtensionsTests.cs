using ElementaryCellulaAutomata.Business.Extensions;
using FluentAssertions;

namespace ElementaryCellulaAutomata.Tests.Extensions
{
    public class IntegerExtensionsTests
    {
        [Theory]
        [InlineData(0, "00000000")]
        public void ToBinaryNumberString_WHenCalled_ShouldReturnExcpected(int value, string expected)
        {
            // act
            var result = value.ToBinaryNumberString();

            // assert
            result.Should().Be(expected);
        }
    }
}
