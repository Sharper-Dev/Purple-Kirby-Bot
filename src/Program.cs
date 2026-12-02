using Microsoft.Extensions.Hosting;
using NetCord;
using NetCord.Gateway;
using NetCord.Hosting.Gateway;
using NetCord.Hosting.Services;
using NetCord.Hosting.Services.ApplicationCommands;
using NetCord.Rest;

var builder = Host.CreateApplicationBuilder(args);

var token = builder.Configuration["Discord:Token"] ?? throw new InvalidOperationException("No token.");
builder.Services.AddDiscordGateway(options =>
{
    options.Token = token;
    options.Intents = GatewayIntents.Guilds | GatewayIntents.GuildMessages | GatewayIntents.MessageContent;
});
builder.Services.AddApplicationCommands();
builder.Services.AddGatewayHandlers(typeof(Program).Assembly);

var host = builder.Build();

host.AddModules(typeof(Program).Assembly);

await host.RunAsync();