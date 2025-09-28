// T040 Integration: reopen flow version increment then second closure snapshot distinct
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;

namespace Integration;

public class ReopenVersioningIntegrationTests
{
    [Fact]
    public async Task ReopenShouldIncrementVersionAndNewSnapshot()
    {
        false.Should().BeTrue("reopen/versioning scenario not implemented yet");
        await Task.CompletedTask;
    }
}
