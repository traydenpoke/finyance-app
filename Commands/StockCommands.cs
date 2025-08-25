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
      [Autocomplete(typeof(StockSymbolAutocompleteHandler))] string symbol,
      decimal amount, decimal cost
    )
    {
      var userId = (long)Context.User.Id;
      var result = await _assetService.UpdateAmountAsync(AssetType.Stock, userId, accountId, symbol, amount, cost);

      var message = result.Success ? $"Amount updated. New amount: {result.Data.Amount}." : result.Message;
      await RespondAsync(message);
    }

    [SlashCommand("set", "Set stock amount.")]
    public async Task SetStockAmountAsync(
      [Autocomplete(typeof(AccountAutocompleteHandler))] int accountId,
      [Autocomplete(typeof(StockSymbolAutocompleteHandler))] string symbol,
      decimal amount, decimal cost
    )
    {
      var userId = (long)Context.User.Id;
      var result = await _assetService.SetAmountAsync(AssetType.Stock, userId, accountId, symbol, amount, cost);

      var message = result.Success ? $"Amount updated. New amount: {result.Data.Amount}." : result.Message;
      await RespondAsync(message);
    }
  }
}
