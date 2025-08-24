using Discord.Interactions;
using FinyanceApp.Services;

namespace FinyanceApp.Commands
{
  public class TestCommands : InteractionModuleBase<SocketInteractionContext>
  {
    private readonly TestService _testService;

    public TestCommands(TestService testService)
    {
      _testService = testService;
    }

    [SlashCommand("test", "get user creation time")]
    public async Task TestAsync(long userId)
    {
      await RespondAsync(":3");
    }
  }
}
