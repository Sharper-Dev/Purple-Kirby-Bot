using NetCord;
using NetCord.Rest;
using NetCord.Services.ApplicationCommands;
using NetCord.Services;

namespace PurpleKirbyBot.Modules
{
    [SlashCommand("user", "Get information about a user.")]
    public class UserInfoModule : ApplicationCommandModule<ApplicationCommandContext>
    {
        [SubSlashCommand("info", "Get information about a user.")]
        public async Task UserInfo(User? user = null)
        {
            user ??= Context.User;
            var botUser = Context.Client.Cache.User;
            var embed = new EmbedProperties()
            {
                Title = $"Informações do usuário {user.Username}",
                Timestamp = DateTimeOffset.UtcNow,
                Color = new(0xB036FF),
                Footer = new()
                {
                    Text = "Purple Kirby Bot",
                    IconUrl = botUser.GetAvatarUrl().ToString() ?? botUser.DefaultAvatarUrl.ToString(),
                },
                Thumbnail = user.GetAvatarUrl().ToString() ?? user.DefaultAvatarUrl.ToString(),
                Fields =
                [
                    new()
                    {
                        Name = "Nome Global:",
                        Value = user.GlobalName ?? "Não definido",
                    },
                    new()
                    {
                        Name = "Nome de usuário:",
                        Value = user.Username,
                    },
                    new()
                    {
                        Name = "ID:",
                        Value = user.Id.ToString(),
                    },
                    new()
                    {
                        Name = "Local:",
                        Value = user.Locale?.ToString() ?? "Não definido",
                    },
                    new()
                    {
                        Name = "Conta criada em:",
                        Value = user.CreatedAt.ToString("f"),
                    },
                ],
            };

            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Embeds = [embed],
                Flags = MessageFlags.Ephemeral
            }));
        }
        
        [SubSlashCommand("avatar", "Get the avatar of a user.")]
        public async Task UserAvatar(User? user = null)
        {
            user ??= Context.User;
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = $"{user.GetAvatarUrl()}",
                Flags = MessageFlags.Ephemeral
            }));
        }
    }
}
