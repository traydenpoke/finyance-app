using Discord;
using Discord.Interactions;
using Discord.WebSocket;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using System.Reflection;
using FinyanceApp.Services;
using FinyanceApp.Data;

namespace FinyanceApp
{
  internal class Program
  {
    private readonly DiscordSocketClient _client;
    private readonly InteractionService _interactionService;
    private readonly IServiceProvider _services;
    private readonly IConfiguration _config;
    private string _discordToken;
    private string _url;
    private string _key;

    public Program()
    {
      // Load env vaiables
      _config = new ConfigurationBuilder()
          .SetBasePath(Path.Combine(AppContext.BaseDirectory, "..\\..\\..\\"))
          .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
          .AddEnvironmentVariables()
          .Build();

      _discordToken = _config["Discord:Token"] ?? throw new Exception("Discord token not set in configuration.");
      _url = _config["SUPABASE_URL"] ?? throw new Exception("Supabase url not set.");
      // _key = _config["SUPABASE_KEY"] ?? throw new Exception("Supabase key not set.");
      _key = _config["SUPABASE_KEY_SERVICE_ROLE"] ?? throw new Exception("Supabase key not set.");


      // Discord client
      var config = new DiscordSocketConfig
      {
        GatewayIntents = GatewayIntents.AllUnprivileged,
        UseInteractionSnowflakeDate = false
      };
      _client = new DiscordSocketClient(config);
      _interactionService = new InteractionService(_client.Rest);

      // Supabase client
      var options = new Supabase.SupabaseOptions
      {
        AutoRefreshToken = true,
        AutoConnectRealtime = true
      };

      // Build DI container
      _services = new ServiceCollection()
          .AddSingleton(_client)
          .AddSingleton(_interactionService)
          .AddSingleton(_config)
          .AddSingleton(provider => new Supabase.Client(_url, _key, options))
          .AddSingleton<TestService>()
          .AddSingleton<AccountService>()
          .AddSingleton<AssetService>()
          .AddSingleton<PostgresService>()
          .BuildServiceProvider();


      // Discord events
      _client.Log += LogAsync;
      _client.Ready += ClientReadyAsync;
      _client.InteractionCreated += HandleInteractionAsync;
    }

    public async Task StartBotAsync()
    {
      // Initialize database
      var supabase = _services.GetRequiredService<Supabase.Client>();
      await supabase.InitializeAsync();

      // Start bot
      await _client.LoginAsync(TokenType.Bot, _discordToken);
      await _client.StartAsync();
      await Task.Delay(-1);
    }

    private async Task ClientReadyAsync()
    {
      await _interactionService.AddModulesAsync(Assembly.GetEntryAssembly(), _services);
      await _interactionService.RegisterCommandsToGuildAsync(696154247326072834);
      Console.WriteLine("Bot ready and slash commands registered.");
    }

    private async Task HandleInteractionAsync(SocketInteraction interaction)
    {
      try
      {
        var ctx = new SocketInteractionContext(_client, interaction);
        await _interactionService.ExecuteCommandAsync(ctx, _services);
      }
      catch (Exception ex)
      {
        Console.WriteLine(ex);
        if (interaction.Type == InteractionType.ApplicationCommand)
        {
          await interaction.GetOriginalResponseAsync()
              .ContinueWith(async msg => await msg.Result.DeleteAsync());
        }
      }
    }

    private Task LogAsync(LogMessage message)
    {
      Console.WriteLine(message.ToString());
      return Task.CompletedTask;
    }

    static void Main(string[] args) =>
        new Program().StartBotAsync().GetAwaiter().GetResult();
  }
}
