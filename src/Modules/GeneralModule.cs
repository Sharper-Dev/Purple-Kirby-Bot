using NetCord;
using NetCord.Rest;
using NetCord.Services.ApplicationCommands;
using NetCord.Services;
namespace PurpleKirbyBot.Modules
{
    public class GeneralModule : ApplicationCommandModule<ApplicationCommandContext>
    {
        [SlashCommand("poyo", "Poyo!")]
        public async Task Ping()
        {
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = "Poyo!"
            }));
        }
    }
}
