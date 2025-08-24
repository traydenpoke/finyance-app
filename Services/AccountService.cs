using FinyanceApp.Data;
using FinyanceApp.Results;

namespace FinyanceApp.Services
{

  public class AccountService
  {
    private readonly PostgresService _postgres;

    public AccountService(PostgresService postgres)
    {
      _postgres = postgres;
    }

    public async Task<ServiceResult<Account>> CreateAccountAsync(long userId, string name)
    {
      // see if account with name already exists
      var account = await _postgres.GetSingleAsync<Account>(new()
      {
        { "user_id", userId },
        { "name", name }
      });

      if (account != null)
      {
        return ServiceResult<Account>.Fail("Account with this name already exists.");
      }

      // create account
      var newAccount = new Account
      {
        UserId = userId,
        Name = name
      };

      var inserted = await _postgres.InsertAsync(newAccount);
      return ServiceResult<Account>.Ok(inserted);
    }

    public async Task<ServiceResult<List<Account>>> GetAllAccountsAsync(long userId)
    {
      var accounts = await _postgres.GetManyAsync<Account>(new()
      {
        { "user_id", userId }
      });
      return accounts == null ? ServiceResult<List<Account>>.Fail("Failed to fetch accounts.") : ServiceResult<List<Account>>.Ok(accounts);
    }

    public async Task<ServiceResult<Account>> GetAccountAsync(long userId, int accountId)
    {
      var account = await _postgres.GetSingleAsync<Account>(new() {
        { "user_id", userId },
        { "account_id", accountId }
      });

      return account == null
        ? ServiceResult<Account>.Fail("Failed to fetch account.")
        : ServiceResult<Account>.Ok(account);
    }

    public async Task<ServiceResult<Account>> ChangeAccountNameAsync(long userId, int accountId, string name)
    {
      // check to make sure account exists & name is different
      var account = (await GetAccountAsync(userId, accountId)).Data;
      if (account == null)
        return ServiceResult<Account>.Fail("Account does not exist.");

      if (account.Name == name)
        return ServiceResult<Account>.Fail("Name must be different from current name.");


      // ensure account with name doesn't already exist
      var nameCheck = await _postgres.GetSingleAsync<Account>(new()
      {
        { "user_id", userId },
        { "name", name }
      });

      if (nameCheck != null)
        return ServiceResult<Account>.Fail("Cannot change name to one that already exists.");


      // update name
      account.Name = name;
      var accountUpdate = await _postgres.UpdateSingleAsync(account);

      return accountUpdate == null
        ? ServiceResult<Account>.Fail("Failed to create account.")
        : ServiceResult<Account>.Ok(accountUpdate);
    }

    public async Task<ServiceResult<bool>> DeleteAccountAsync(long userId, int accountId)
    {
      // ensure account exists
      var account = (await GetAccountAsync(userId, accountId)).Data;
      if (account == null)
        return ServiceResult<bool>.Fail("Account does not exist.");

      // delete account
      var deleted = await _postgres.DeleteAsync(account);
      return deleted == null
        ? ServiceResult<bool>.Fail("Failed to delete account.")
        : ServiceResult<bool>.Ok(deleted);
    }

    public async Task<ServiceResult<Account>> ChangeAccountBalanceAsync(long userId, int accountId, decimal change)
    {
      // ensure account exists
      var account = (await GetAccountAsync(userId, accountId)).Data;
      if (account == null)
        return ServiceResult<Account>.Fail("Account does not exist.");

      // new balance after change must be >= 0
      var newBalance = account.Balance + change;
      if (newBalance < 0)
        return ServiceResult<Account>.Fail("Cannot set balance to less than 0.");

      // update balance
      account.Balance = newBalance;
      var accountUpdate = await _postgres.UpdateSingleAsync(account);

      return accountUpdate == null
        ? ServiceResult<Account>.Fail("Failed to update balance.")
        : ServiceResult<Account>.Ok(accountUpdate);
    }

    public async Task<ServiceResult<Account>> SetAccountBalanceAsync(long userId, int accountId, decimal balance)
    {
      // ensure account exists
      var account = (await GetAccountAsync(userId, accountId)).Data;
      if (account == null)
        return ServiceResult<Account>.Fail("Account does not exist.");

      // balance must be >= 0
      if (balance < 0)
        return ServiceResult<Account>.Fail("Balance cannot be less than 0.");

      // update balance
      account.Balance = balance;
      var accountUpdate = await _postgres.UpdateSingleAsync(account);

      return accountUpdate == null
        ? ServiceResult<Account>.Fail("Failed to set balance.")
        : ServiceResult<Account>.Ok(accountUpdate);
    }
  }
}
