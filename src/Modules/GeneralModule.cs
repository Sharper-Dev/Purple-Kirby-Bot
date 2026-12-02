using NetCord;
using NetCord.Rest;
using NetCord.Services.ApplicationCommands;
using NetCord.Services;
namespace PurpleKirbyBot.Modules
{
    public class GeneralModule : ApplicationCommandModule<ApplicationCommandContext>
    {
        [SlashCommand("ping", "Ping!")]
        public async Task Ping()
        {
            DateTime sentAt = DateTime.UtcNow;
            var callback = InteractionCallback.Message("Calculando...");
            await RespondAsync(callback);

            DateTime editedAt = DateTime.UtcNow;
            await ModifyResponseAsync(m => m.Content = "Editando...");
            DateTime afterEdit = DateTime.UtcNow;

            double latencyMs = (afterEdit - sentAt).TotalMilliseconds;
            await ModifyResponseAsync(m => m.Content = $"Pong! {latencyMs:F1}ms");
        }
        [SlashCommand("interaction", "Test interaction")]
        public async Task Interaction()
        {
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = "Essa é a primeira mensagem",
                Flags = MessageFlags.Ephemeral
            }));
            await Context.Channel.SendMessageAsync("Primeira mensagem solta no canal!");
            await Context.Channel.SendMessageAsync("Segunda mensagem independente!");
        }
        
        // [UserCommand("ID")]
        // public static string Id(User user) => user.Id.ToString();

        // [MessageCommand("Timestamp")]
        // public static string Timestamp(RestMessage message) => message.CreatedAt.ToString();
    }
}