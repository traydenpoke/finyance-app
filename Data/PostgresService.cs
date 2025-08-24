using System.Linq.Expressions;
using Supabase.Postgrest.Models;
using Supabase.Postgrest.Interfaces;

namespace FinyanceApp.Data
{
  public class PostgresService
  {
    private readonly Supabase.Client _client;

    public PostgresService(Supabase.Client client)
    {
      _client = client;
    }

    private IPostgrestTable<T> BuildQuery<T>(Dictionary<string, object> filters) where T : BaseModel, new()
    {
      IPostgrestTable<T> query = _client.From<T>();
      foreach (var kv in filters)
        query = query.Filter(kv.Key, Supabase.Postgrest.Constants.Operator.Equals, kv.Value.ToString());

      return query;
    }

    /// <summary>
    /// Fetch a single record with 0, 1, or multiple predicates.
    /// </summary>
    public async Task<T?> GetSingleAsync<T>(Dictionary<string, object> filters)
      where T : BaseModel, new()
    {
      var query = BuildQuery<T>(filters);
      var result = await query.Single();
      return result;
    }

    /// <summary>
    /// Fetch all records with 0, 1, or multiple predicates.
    /// </summary>
    public async Task<List<T>?> GetManyAsync<T>(Dictionary<string, object> filters)
    where T : BaseModel, new()
    {
      var query = BuildQuery<T>(filters);
      var results = await query.Get();
      return results.Models;
    }


    /// <summary>
    /// Insert a new record
    /// </summary>
    public async Task<T?> InsertAsync<T>(T entity) where T : BaseModel, new()
    {
      var response = await _client.From<T>().Insert(entity);
      return response.Models.FirstOrDefault();
    }

    /// <summary>
    /// Update a single record
    /// </summary>
    public async Task<T?> UpdateSingleAsync<T>(T entity) where T : BaseModel, new()
    {
      var response = await _client.From<T>().Update(entity);
      return response.Models.FirstOrDefault();
    }

    /// <summary>
    /// Update specific field of a single record
    /// </summary>
    public async Task<T?> UpdateSingleFieldAsync<T>(
      Expression<Func<T, bool>> predicate,
      Action<T> updateAction)
      where T : BaseModel, new()
    {
      // Find existing row (or just construct with key if you already know it)
      var row = await _client.From<T>().Where(predicate).Single();

      if (row == null) return null;

      // Apply changes
      updateAction(row);

      // Update in DB
      var response = await _client.From<T>().Update(row);
      return response.Models.FirstOrDefault();
    }

    /// <summary>
    /// Delete a single record
    /// </summary>
    public async Task<bool> DeleteAsync<T>(T entity) where T : BaseModel, new()
    {
      var response = await _client.From<T>().Delete(entity);
      return response.Models.Any(); // true if deleted
    }
  }
}
