using Microsoft.Extensions.Hosting;
using NetCord;
using NetCord.Hosting.Gateway;
using NetCord.Hosting.Services;
using NetCord.Hosting.Services.ApplicationCommands;
using NetCord.Rest;

var builder = Host.CreateApplicationBuilder(args);

var token = builder.Configuration["Discord:Token"] ?? throw new InvalidOperationException("No token.");
builder.Services.AddDiscordGateway(options =>
{
    options.Token = token;
});
builder.Services.AddApplicationCommands();

var host = builder.Build();

host.AddSlashCommand("ping", "Ping!", () => "Pong!");
host.AddUserCommand("Username", (User user) => user.Username);
host.AddMessageCommand("Length", (RestMessage message) => message.Content.Length.ToString());

await host.RunAsync();
