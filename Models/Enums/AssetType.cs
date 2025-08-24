namespace FinyanceApp.Models.Enums
{
  public enum AssetType { Stock, Crypto }

  public static class AssetTypeExtensions
  {
    public static string ToDbString(this AssetType type)
    {
      return type.ToString().ToLower();
    }
  }

}