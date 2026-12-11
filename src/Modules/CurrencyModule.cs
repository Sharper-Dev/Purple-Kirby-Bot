using NetCord;
using NetCord.Rest;
using NetCord.Services.ApplicationCommands;
using NetCord.Services;
using PurpleKirbyBot.Attributes;
using PurpleKirbyBot.Database;
using PurpleKirbyBot.Models;
using PurpleKirbyBot.Services;

namespace PurpleKirbyBot.Modules
{
    [SlashCommand("stars", "Get stars information.")]
    public class CurrencyModule(CurrencyService currencyService) : ApplicationCommandModule<ApplicationCommandContext>
    {
        private readonly CurrencyService _currencyService = currencyService;

        [SubSlashCommand("daily", "Claim daily stars.")]
        public async Task GetDaily()
        {
            var now = DateTime.UtcNow;
            var lastDailyClaimed = await _currencyService.GetLastDailyClaimed(Context.User.Id);

            if (!await _currencyService.CheckDaily(Context.User.Id))
            {
                await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
                {
                    Content = $"Você já reivindicou suas estrelas diárias nas últimas 24 horas. Você poderá reivindicá-las novamente em {(lastDailyClaimed.AddHours(24) - now).ToString(@"hh\:mm\:ss")} horas."
                }));
                return;
            }
            
            var newBalance = await _currencyService.GiveDailyReward(Context.User.Id);
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = $"Você reivindicou suas estrelas diárias! Você recebeu 1000 estrelas. :star:\nSeu novo saldo é: {newBalance} estrelas."
            }));
        }
        
        [SubSlashCommand("send", "Sends stars to another user.")]
        public async Task SendStarsCommand(User receiver, int amount)
        {
            var sender = Context.User;
            try
            {
                await _currencyService.SendStars(sender.Id, receiver.Id, amount);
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
            var starsCount = await _currencyService.GetUserStars(user.Id);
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
            await _currencyService.SetUserStars(user.Id, amount);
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
            int currentCount = await _currencyService.GetUserStars(user.Id);
            await _currencyService.SetUserStars(user.Id, currentCount + amount);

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
            int currentCount = await _currencyService.GetUserStars(user.Id);
            await _currencyService.SetUserStars(user.Id, currentCount - amount);
        
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = $"{amount} estrelas foram removidas de {user.Username}."
            }));
        }
    }
}
