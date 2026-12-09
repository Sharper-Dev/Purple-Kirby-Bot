using NetCord;
using NetCord.Rest;
using NetCord.Services.ApplicationCommands;
using NetCord.Services;
using PurpleKirbyBot.Attributes;

namespace PurpleKirbyBot.Modules
{
    [SlashCommand("stars", "Get stars information.")]
    public class CurrencyModule : ApplicationCommandModule<ApplicationCommandContext>
    {
        private static Dictionary<ulong, int> _starsDictionary = [];

        public static void SetUserStars(ulong userId, int starsCount)
        {
            if (!_starsDictionary.TryAdd(userId, starsCount))
            {
                _starsDictionary[userId] = starsCount;
            }
        }

        public static void SendStars(ulong senderId, ulong receiverId, int amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Amount must be greater than zero.", nameof(amount));
            }

            int senderStars = GetUserStars(senderId);
            if (senderStars < amount)
            {
                throw new InvalidOperationException("Sender does not have enough stars.");
            }

            SetUserStars(senderId, senderStars - amount);
            int receiverStars = GetUserStars(receiverId);
            SetUserStars(receiverId, receiverStars + amount);
        }
        [SubSlashCommand("send", "Sends stars to another user.")]
        public async Task SendStarsCommand(User receiver, int amount)
        {
            var sender = Context.User;
            try
            {
                SendStars(sender.Id, receiver.Id, amount);
                await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
                {
                    Content = $"{sender.Username} enviou {amount} estrelas para {receiver.Username}! :star:"
                }));
            }
            catch (Exception ex)
            {
                await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
                {
                    Content = $"Erro ao enviar estrelas: {ex.Message}"
                }));
            }
        }
        public static int GetUserStars(ulong userId)
        {
            if (_starsDictionary.TryGetValue(userId, out int starsCount))
            {
                return starsCount;
            }
            return 0;
        }
        
        [SubSlashCommand("get", "Gets stars count of a user.")]
        public async Task GetStars(User? user = null)
        {
            user ??= Context.User;
            var starsCount = GetUserStars(user.Id);
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = $"{user.Username} tem {starsCount} estrelas! :star:"
            }));
        }

        [OwnerOnly]
        [SubSlashCommand("set", "[OWNER ONLY] Sets stars count of a user.")]
        public async Task SetStars(User? user = null, int amount = 0)
        {
            user ??= Context.User;
            SetUserStars(user.Id, amount);
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = $"{amount} estrelas foram definidas para {user.Username}! :star:"
            }));
        }
        
        [OwnerOnly]
        [SubSlashCommand("add", "[OWNER ONLY] Adds stars to a user.")]
        public async Task AddStars(User? user = null, int amount = 0)
        {
            user ??= Context.User;
            int currentCount = GetUserStars(user.Id);
            SetUserStars(user.Id, currentCount + amount);
            
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = $"{amount} estrelas foram adicionadas a {user.Username}! :star:"
            }));
        }

        [OwnerOnly]
        [SubSlashCommand("remove", "[OWNER ONLY] Removes stars from a user.")]
        public async Task RemoveStars(User? user = null, int amount = 0)
        {
            user ??= Context.User;
            int currentCount = GetUserStars(user.Id);
            SetUserStars(user.Id, currentCount - amount);
            
            if (_starsDictionary.ContainsKey(user.Id))
            {
                _starsDictionary[user.Id] -= amount;
            }
            else
            {
                _starsDictionary[user.Id] = amount;
            }
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = $"{amount} estrelas foram removidas de {user.Username}."
            }));
        }
    }
}
