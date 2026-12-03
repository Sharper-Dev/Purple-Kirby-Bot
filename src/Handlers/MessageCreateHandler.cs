using Microsoft.Extensions.Logging;
using NetCord.Gateway;
using NetCord.Hosting.Gateway;

namespace PurpleKirbyBot.Handlers
{
    public class MessageCreateHandler(ILogger<MessageCreateHandler> logger) : IMessageCreateGatewayHandler
    {
        public ValueTask HandleAsync(Message message)
        {
            // logger.LogInformation("Message received: {Message}", message.Content);
            return default;
        }
    }
}