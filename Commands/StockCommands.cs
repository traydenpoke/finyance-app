using Discord.Interactions;
using FinyanceApp.Services;
using FinyanceApp.Commands.Autocomplete;
using FinyanceApp.Models.Enums;


namespace FinyanceApp.Commands
{
  [Group("stock", "Manage stocks.")]
  public class StockCommands : InteractionModuleBase<SocketInteractionContext>
  {
    private readonly AssetService _assetService;

    public StockCommands(AssetService assetService)
    {
      _assetService = assetService;
    }

    [SlashCommand("update", "Update stock amount.")]
    public async Task UpdateStockAmountAsync(
      [Autocomplete(typeof(AccountAutocompleteHandler))] int accountId,
      [Autocomplete(typeof(StockAmountAutocompleteHandler))] string symbol,
      decimal amount
    )
    {
      var userId = (long)Context.User.Id;
      var result = await _assetService.UpdateAmountAsync(AssetType.Stock, userId, accountId, symbol, amount);

      var message = result.Success ? $"Amount updated. New amount: {result.Data.Amount}." : result.Message;
      await RespondAsync(message);
    }
  }
}
