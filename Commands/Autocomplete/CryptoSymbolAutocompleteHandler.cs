using Discord;
using Discord.Interactions;
using FinyanceApp.Models.Enums;
using FinyanceApp.Services;

namespace FinyanceApp.Commands.Autocomplete
{
  public class CryptoSymbolAutocompleteHandler : AutocompleteHandler
  {
    private readonly AssetService _assetService;

    public CryptoSymbolAutocompleteHandler(AssetService assetService)
    {
      _assetService = assetService;
    }

    public override async Task<AutocompletionResult> GenerateSuggestionsAsync(
    IInteractionContext context,
    IAutocompleteInteraction autocompleteInteraction,
    IParameterInfo parameter,
    IServiceProvider services)
    {
      string userInput = autocompleteInteraction.Data.Current.Value?.ToString() ?? "";

      // look at other options the user has already provided
      var accountOption = autocompleteInteraction.Data.Options
          .FirstOrDefault(o => o.Name == "account-id"); // Discord lowercases

      int? accountId = null;
      if (accountOption?.Value != null && int.TryParse(accountOption.Value.ToString(), out var parsedId))
        accountId = parsedId;

      if (accountId == null)
      {
        return AutocompletionResult.FromSuccess(new[]
        {
            new AutocompleteResult("Select an account first", "")
          });
      }

      // get current symbols
      var userId = (long)context.User.Id;
      var result = await _assetService.GetAllSymbolsAsync(AssetType.Crypto, userId, accountId.Value);
      var existingSymbols = result.Data ?? new List<string>();

      var matches = existingSymbols
          .Where(s => s.StartsWith(userInput, StringComparison.OrdinalIgnoreCase))
          .Take(5)
          .Select(s => new AutocompleteResult(s, s))
          .ToList();

      if (!string.IsNullOrWhiteSpace(userInput) &&
          !matches.Any(m => m.Name.Equals(userInput, StringComparison.OrdinalIgnoreCase)))
      {
        matches.Insert(0, new AutocompleteResult($"New crypto: \"{userInput}\"", userInput));
      }

      return AutocompletionResult.FromSuccess(matches);
    }

  }
}
