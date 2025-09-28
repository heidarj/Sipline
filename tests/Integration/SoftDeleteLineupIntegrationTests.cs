// T044 Integration: soft delete beer retains in recap & aggregates
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;

namespace Integration;

public class SoftDeleteLineupIntegrationTests
{
    [Fact]
    public async Task SoftDeletedBeerShouldRemainInRecap()
    {
        false.Should().BeTrue("soft delete lineup scenario not implemented yet");
        await Task.CompletedTask;
    }
}
