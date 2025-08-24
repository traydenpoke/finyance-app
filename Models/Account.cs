using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

[Table("accounts")]
public class Account : BaseModel
{
  [PrimaryKey("id")]
  public int Id { get; set; }

  [Column("user_id")]
  public long UserId { get; set; }

  [Column("name")]
  public string Name { get; set; }

  [Column("balance")]
  public decimal Balance { get; set; }

  public override string ToString()
  {
    return $"{Id}: {Name} - ${Balance}";
  }
}
