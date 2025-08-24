using Discord.Interactions;
using FinyanceApp.Services;
using FinyanceApp.Commands.Autocomplete;


namespace FinyanceApp.Commands
{
  [Group("account", "Manage accounts.")]
  public class AccountCommands : InteractionModuleBase<SocketInteractionContext>
  {
    private readonly AccountService _accountService;

    public AccountCommands(AccountService accountService)
    {
      _accountService = accountService;
    }

    [SlashCommand("create", "Create account.")]
    public async Task CreateAccountAsync(string name)
    {
      var userId = (long)Context.User.Id;
      var result = await _accountService.CreateAccountAsync(userId, name);

      var message = result.Success ? $"Created account {name}." : result.Message;
      await RespondAsync(message);
    }

    [SlashCommand("list", "List accounts.")]
    public async Task ListAccountAsync()
    {
      var userId = (long)Context.User.Id;

      var result = await _accountService.GetAllAccountsAsync(userId);
      var accounts = result.Data;

      if (accounts == null)
      {
        await RespondAsync(result.Message);
        return;
      }

      if (accounts.Count == 0)
      {
        await RespondAsync("No accounts exist for this user.");
        return;
      }

      var message = string.Join("\n", accounts);
      await RespondAsync(message);
    }

    [SlashCommand("change", "Change account name.")]
    public async Task ChangeAccountNameAsync([Summary("account"),
        Autocomplete(typeof(AccountAutocompleteHandler))] int accountId, string name)
    {
      var userId = (long)Context.User.Id;
      var result = await _accountService.ChangeAccountNameAsync(userId, accountId, name);

      var message = result.Success ? "Changed account name." : result.Message;
      await RespondAsync(message);
    }

    [SlashCommand("delete", "Delete account.")]
    public async Task DeleteAccountAsync([Summary("account"),
        Autocomplete(typeof(AccountAutocompleteHandler))] int accountId)
    {
      var userId = (long)Context.User.Id;
      var result = await _accountService.DeleteAccountAsync(userId, accountId);
      var message = result.Success ? $"Account successfully deleted." : result.Message;
      await RespondAsync(message);
    }
  }
}
