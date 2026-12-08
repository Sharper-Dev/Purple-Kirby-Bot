using NetCord;
using NetCord.Rest;
using NetCord.Services.ApplicationCommands;
using NetCord.Services;

namespace PurpleKirbyBot.Modules
{
    [SlashCommand("stars", "Get stars information.")]
    public class CurrencyModule : ApplicationCommandModule<ApplicationCommandContext>
    {
        private static Dictionary<ulong, int> _starsDictionary = [];

        [SubSlashCommand("get", "Gets stars count of a user.")]
        public async Task GetStars(User? user = null)
        {
            user ??= Context.User;
            if (!_starsDictionary.TryGetValue(user.Id, out var starsCount))
            {
                starsCount = 0;
            }
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = $"{user.Username} tem {starsCount} estrelas! :star:",
                Flags = MessageFlags.Ephemeral
            }));
        }
        [SubSlashCommand("add", "Adds stars to a user.")]
        public async Task AddStars(User? user = null, int amount = 0)
        {
            user ??= Context.User;
            if (_starsDictionary.ContainsKey(user.Id))
            {
                _starsDictionary[user.Id] += amount;
            }
            else
            {
                _starsDictionary[user.Id] = amount;
            }
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = $"{amount} estrelas foram adicionadas a {user.Username}! :star:",
                Flags = MessageFlags.Ephemeral
            }));
        }
    }
}
