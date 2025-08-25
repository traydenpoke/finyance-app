using Discord.Interactions;
using FinyanceApp.Services;
using FinyanceApp.Commands.Autocomplete;
using FinyanceApp.Models.Enums;


namespace FinyanceApp.Commands
{
  [Group("crypto", "Manage crypto.")]
  public class CryptoCommands : InteractionModuleBase<SocketInteractionContext>
  {
    private readonly AssetService _assetService;

    public CryptoCommands(AssetService assetService)
    {
      _assetService = assetService;
    }

    [SlashCommand("update", "Update crypto amount.")]
    public async Task UpdateCryptoAmountAsync(
      [Autocomplete(typeof(AccountAutocompleteHandler))] int accountId,
      [Autocomplete(typeof(CryptoSymbolAutocompleteHandler))] string symbol,
      decimal amount, decimal cost
    )
    {
      var userId = (long)Context.User.Id;
      var result = await _assetService.UpdateAmountAsync(AssetType.Crypto, userId, accountId, symbol, amount, cost);

      var message = result.Success ? $"Amount updated. New amount: {result.Data.Amount}." : result.Message;
      await RespondAsync(message);
    }

    [SlashCommand("set", "Set crypto amount.")]
    public async Task SetCryptoAmountAsync(
      [Autocomplete(typeof(AccountAutocompleteHandler))] int accountId,
      [Autocomplete(typeof(CryptoSymbolAutocompleteHandler))] string symbol,
      decimal amount, decimal cost
    )
    {
      var userId = (long)Context.User.Id;
      var result = await _assetService.SetAmountAsync(AssetType.Crypto, userId, accountId, symbol, amount, cost);

      var message = result.Success ? $"Amount updated. New amount: {result.Data.Amount}." : result.Message;
      await RespondAsync(message);
    }
  }
}
