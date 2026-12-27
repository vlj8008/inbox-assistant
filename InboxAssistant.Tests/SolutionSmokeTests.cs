namespace InboxAssistant.Tests;

public class SolutionSmokeTests
{
    [Fact]
    public void CoreAssembly_LoadsSuccessfully()
    {
        var assembly = typeof(InboxAssistant.Core.Class1).Assembly;

        Assert.NotNull(assembly);
        Assert.Equal("InboxAssistant.Core", assembly.GetName().Name);
    }
}
