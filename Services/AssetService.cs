using FinyanceApp.Data;
using FinyanceApp.Models.Enums;
using FinyanceApp.Results;

namespace FinyanceApp.Services
{

  public class AssetService
  {
    private readonly PostgresService _postgres;

    public AssetService(PostgresService postgres)
    {
      _postgres = postgres;
    }

    public async Task<ServiceResult<Asset>> GetAccountAssetAsync(AssetType type, long userId, int accountId, string symbol)
    {
      string typeStr = type.ToDbString();

      var result = await _postgres.GetSingleAsync<Asset>(new()
      {
          { "type", typeStr },
          { "user_id", userId },
          { "account_id", accountId },
          { "symbol", symbol }
      });
      return result == null
        ? ServiceResult<Asset>.Fail("Asset does not exist.")
        : ServiceResult<Asset>.Ok(result);
    }

    public async Task<ServiceResult<List<Asset>>> GetAccountAssetsAsync(AssetType type, long userId, int accountId)
    {
      string typeStr = type.ToDbString();

      var result = await _postgres.GetManyAsync<Asset>(new()
      {
          { "type", typeStr },
          { "user_id", userId },
          { "account_id", accountId }
      });
      return result == null
        ? ServiceResult<List<Asset>>.Fail("Failed to fetch assets for user.")
        : ServiceResult<List<Asset>>.Ok(result);
    }

    public async Task<ServiceResult<List<string>>> GetAllSymbolsAsync(AssetType type, long userId, int accountId)
    {
      // get all assets for user
      var assets = await GetAccountAssetsAsync(type, userId, accountId);
      if (!assets.Success)
        return ServiceResult<List<string>>.Fail("Failed to fetch symbols.");

      var symbols = new List<string>();
      foreach (var asset in assets.Data)
      {
        symbols.Add(asset.Symbol);
      }
      return ServiceResult<List<string>>.Ok(symbols);
    }

    public async Task<ServiceResult<Asset>> CreateAssetAsync(AssetType type, long userId, int accountId, string symbol)
    {
      // see if asset with symbol already exists in account
      var asset = (await GetAccountAssetAsync(type, userId, accountId, symbol)).Data;
      if (asset != null)
        return ServiceResult<Asset>.Fail("Asset with this symbol already exists.");

      // create asset
      var newAsset = new Asset
      {
        UserId = userId,
        AccountId = accountId,
        Type = type.ToDbString(),
        Symbol = symbol
      };

      var inserted = await _postgres.InsertAsync(newAsset);
      return ServiceResult<Asset>.Ok(inserted);
    }

    // update amount (+/-)
    public async Task<ServiceResult<Asset>> UpdateAmountAsync(AssetType type, long userId, int accountId, string symbol, decimal amount, decimal cost)
    {
      // check if asset exists
      var asset = (await GetAccountAssetAsync(type, userId, accountId, symbol)).Data;

      // asset is new, create asset
      if (asset == null)
      {
        var createResult = await CreateAssetAsync(type, userId, accountId, symbol);
        if (!createResult.Success)
          return ServiceResult<Asset>.Fail("Failed to create a new asset.");

        asset = createResult.Data;
      }

      // new amount and cost after update must be >= 0
      var newAmount = asset.Amount + amount;
      if (newAmount < 0)
        return ServiceResult<Asset>.Fail("Cannot set amount to less than 0.");

      var newCost = asset.Cost + cost;
      if (newCost < 0)
        return ServiceResult<Asset>.Fail("Cannot set cost to less than 0.");

      // update amount
      return await SetAssetAmountAsync(asset, newAmount, newCost);
    }

    // set flat amount
    public async Task<ServiceResult<Asset>> SetAmountAsync(AssetType type, long userId, int accountId, string symbol, decimal amount, decimal cost)
    {
      // check if asset exists
      var asset = (await GetAccountAssetAsync(type, userId, accountId, symbol)).Data;

      // asset is new, create asset
      if (asset == null)
      {
        var createResult = await CreateAssetAsync(type, userId, accountId, symbol);
        if (!createResult.Success)
          return ServiceResult<Asset>.Fail("Failed to create a new asset.");

        asset = createResult.Data;
      }

      // update amount
      return await SetAssetAmountAsync(asset, amount, cost);
    }

    // helper
    private async Task<ServiceResult<Asset>> SetAssetAmountAsync(Asset asset, decimal amount, decimal cost)
    {
      asset.Amount = amount;
      asset.Cost = cost;

      var assetUpdate = await _postgres.UpdateSingleAsync(asset);

      return assetUpdate == null
        ? ServiceResult<Asset>.Fail("Failed to update amount.")
        : ServiceResult<Asset>.Ok(assetUpdate);
    }
  }
}
