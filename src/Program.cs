using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;
using PurpleKirbyBot.Database;
using PurpleKirbyBot.Services;
using NetCord;
using NetCord.Gateway;
using NetCord.Hosting.Gateway;
using NetCord.Hosting.Services;
using NetCord.Hosting.Services.ApplicationCommands;
using NetCord.Rest;

var builder = Host.CreateApplicationBuilder(args);

var connectionString = "Data Source=PurpleKirbyBot.db";

var token = builder.Configuration["Discord:Token"] ?? throw new InvalidOperationException("No token.");
builder.Services.AddDiscordGateway(options =>
{
    options.Token = token;
    options.Intents = GatewayIntents.Guilds | GatewayIntents.GuildMessages | GatewayIntents.MessageContent;
});
builder.Services.AddApplicationCommands();
builder.Services.AddGatewayHandlers(typeof(Program).Assembly);
builder.Services.AddDbContext<BotDatabase>(options =>
{
    options.UseSqlite(connectionString);
});
builder.Services.AddScoped<CurrencyService>();
var host = builder.Build();
using (var scope = host.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<BotDatabase>();
    dbContext.Database.EnsureCreated();
}
host.AddModules(typeof(Program).Assembly);

await host.RunAsync();