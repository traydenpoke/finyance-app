using Discord.Interactions;
using FinyanceApp.Services;
using FinyanceApp.Commands.Autocomplete;


namespace FinyanceApp.Commands
{
  [Group("cash", "Manage cash.")]
  public class CashCommands : InteractionModuleBase<SocketInteractionContext>
  {
    private readonly AccountService _accountService;

    public CashCommands(AccountService accountService)
    {
      _accountService = accountService;
    }

    [SlashCommand("change", "Add or subtract cash from account.")]
    public async Task ChangeBalanceAsync([Summary("account"),
        Autocomplete(typeof(AccountAutocompleteHandler))] int accountId, decimal change)
    {
      var userId = (long)Context.User.Id;
      var result = await _accountService.ChangeAccountBalanceAsync(userId, accountId, change);

      var message = result.Success ? $"New balance: ${result.Data.Balance}" : result.Message;
      await RespondAsync(message);
    }

    [SlashCommand("set", "Set cash balance for account.")]
    public async Task SetBalanceAsync([Summary("account"),
        Autocomplete(typeof(AccountAutocompleteHandler))] int accountId, decimal balance)
    {
      var userId = (long)Context.User.Id;
      var result = await _accountService.SetAccountBalanceAsync(userId, accountId, balance);

      var message = result.Success ? $"New balance: ${result.Data.Balance}" : result.Message;
      await RespondAsync(message);
    }
  }
}
