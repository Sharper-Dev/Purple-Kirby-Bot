using NetCord;
using NetCord.Rest;
using NetCord.Services.ApplicationCommands;
using NetCord.Services;
using PurpleKirbyBot.Attributes;
using PurpleKirbyBot.Database;
using PurpleKirbyBot.Models;

namespace PurpleKirbyBot.Modules
{
    [SlashCommand("stars", "Get stars information.")]
    public class CurrencyModule(BotDatabase db) : ApplicationCommandModule<ApplicationCommandContext>
    {
        public async Task SetUserStars(ulong userId, int starsCount)
        {
            var userInfo = await GetOrCreateAsync(userId);
            userInfo.Stars = starsCount;
            await db.SaveChangesAsync();
        }
        
        public async Task<UserInfo> GetOrCreateAsync(ulong userId)
        {
            var userInfo = await db.UserInfos.FindAsync(userId);
            if (userInfo == null)
            {
                userInfo = new UserInfo
                {
                    Id = userId,
                    Stars = 0,
                    LastDailyClaimed = DateTime.MinValue
                };
                db.UserInfos.Add(userInfo);
                await db.SaveChangesAsync();
            }
            return userInfo;
        }

        public async Task SendStars(ulong senderId, ulong receiverId, int amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Amount must be greater than zero.", nameof(amount));
            }

            int senderStars = await GetUserStars(senderId);
            if (senderStars < amount)
            {
                throw new InvalidOperationException("Sender does not have enough stars.");
            }

            await SetUserStars(senderId, senderStars - amount);
            int receiverStars = await GetUserStars(receiverId);
            await SetUserStars(receiverId, receiverStars + amount);
        }

        public async Task<int> GetUserStars(ulong userId)
        {
            var userInfo = await GetOrCreateAsync(userId);

            return userInfo.Stars;
        }
        
        [SubSlashCommand("daily", "Claim daily stars.")]
        public async Task GetDaily()
        {
            var userInfo = await GetOrCreateAsync(Context.User.Id);
            var now = DateTime.UtcNow;

            if ((now - userInfo.LastDailyClaimed).TotalHours < 24)
            {
                await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
                {
                    Content = $"Você já reivindicou suas estrelas diárias nas últimas 24 horas. Você poderá reivindicá-las novamente em {(userInfo.LastDailyClaimed.AddHours(24) - now).ToString(@"hh\:mm\:ss")} horas."
                }));
                return;
            }
            var currentStars = await GetUserStars(Context.User.Id);
            await SetUserStars(Context.User.Id, currentStars + 1000);
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = $"Você reivindicou suas estrelas diárias! Você recebeu 1000 estrelas. :star:"
            }));
            userInfo.LastDailyClaimed = now;
            await db.SaveChangesAsync();
        }
        
        [SubSlashCommand("send", "Sends stars to another user.")]
        public async Task SendStarsCommand(User receiver, int amount)
        {
            var sender = Context.User;
            try
            {
                await SendStars(sender.Id, receiver.Id, amount);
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
        
        [SubSlashCommand("get", "Gets stars count of a user.")]
        public async Task GetStars(User? user = null)
        {
            user ??= Context.User;
            var starsCount = await GetUserStars(user.Id);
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
            await SetUserStars(user.Id, amount);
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
            int currentCount = await GetUserStars(user.Id);
            await SetUserStars(user.Id, currentCount + amount);
            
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
            int currentCount = await GetUserStars(user.Id);
            await SetUserStars(user.Id, currentCount - amount);
        
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = $"{amount} estrelas foram removidas de {user.Username}."
            }));
        }
    }
}
