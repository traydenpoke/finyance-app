using FinyanceApp.Models.Enums;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

[Table("assets")]
public class Asset : BaseModel
{
  [PrimaryKey("id")]
  public int Id { get; set; }

  [Column("user_id")]
  public long UserId { get; set; }

  [Column("account_id")]
  public int AccountId { get; set; }

  [Reference(typeof(Account))]
  public Account Account { get; set; }

  [Column("type")]
  public string Type { get; set; }

  [Column("symbol")]
  public string Symbol { get; set; }

  [Column("amount")]
  public decimal Amount { get; set; }

  [Column("cost")]
  public decimal Cost { get; set; }
}
