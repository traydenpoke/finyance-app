using Discord;
using Discord.Interactions;
using Discord.WebSocket;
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

    [SlashCommand("clear", "clear chat.")]
    public async Task ClearAsync()
    {
      var channel = Context.Channel as ITextChannel;
      var messages = await channel.GetMessagesAsync(100).FlattenAsync();
      await channel.DeleteMessagesAsync(messages);
      await RespondAsync("done!", ephemeral: true);
    }
  }
}
