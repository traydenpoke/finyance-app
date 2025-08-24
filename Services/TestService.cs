using FinyanceApp.Data;
using FinyanceApp.Results;

namespace FinyanceApp.Services
{

  public class TestService
  {
    private readonly PostgresService _postgres;

    public TestService(PostgresService postgres)
    {
      _postgres = postgres;
    }
  }
}
