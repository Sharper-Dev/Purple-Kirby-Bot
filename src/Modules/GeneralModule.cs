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
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = "Pong!"
            }));
        }
        [SlashCommand("interaction", "Test interaction")]
        public async Task Interaction()
        {
            // await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            // {
            //     Content = "Essa é a primeira mensagem",
            //     Flags = MessageFlags.Ephemeral
            // }));
            // await Context.Channel.SendMessageAsync("Primeira mensagem solta no canal!");
            // await Context.Channel.SendMessageAsync("Segunda mensagem independente!");
            //
            var callback = InteractionCallback.DeferredMessage();
            await RespondAsync(callback);
            await ModifyResponseAsync(message => message.Content = "The response was modified!");
        }
        [SlashCommand("think", "Pensar")]
        public async Task Think()
        {
            var callback = InteractionCallback.DeferredMessage();
            await RespondAsync(callback);
            await Task.Delay(5000);
            await ModifyResponseAsync(message => message.Content = "Pensei!");
        }
        [SlashCommand("embed", "Test embed")]
        public async Task Embed()
        {
            var embed = new EmbedProperties()
            {
                Title = "Welcome to the Baking Club!",
                Description = "Join us for delicious recipes and baking tips!",
                Url = "https://example.com",
                Timestamp = DateTimeOffset.UtcNow,
                Color = new(0xFFA500),
                Footer = new()
                {
                    Text = "Happy Baking!",
                    IconUrl = "https://example.com/images/baking-icon.png",
                },
                Image = "https://example.com/images/cake.jpg",
                Thumbnail = "https://example.com/images/rolling-pin.png",
                Author = new()
                {
                    Name = "Baking Club",
                    Url = "https://example.com",
                    IconUrl = "https://example.com/images/club-logo.png",
                },
                Fields =
                [
                    new()
                    {
                        Name = "Today's Special Recipe",
                        Value = "Chocolate Lava Cake",
                    },
                    new()
                    {
                        Name = "Next Meetup",
                        Value = "Sunday, 4 PM",
                        Inline = true,
                    },
                    new()
                    {
                        Name = "Location",
                        Value = "123 Baker's Street",
                        Inline = true,
                    },
                    new()
                    {
                        Name = "Membership Fee",
                        Value = "Free for the first month!",
                        Inline = true,
                    },
                ],
            };
            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = "Olhe para este embed incrível!",

                Embeds = [embed]
            }));
        }
        // [SlashCommand("autocomplete", "Test autocomplete")]
        // public async Task AutoCompleteTest(string input)
        // {
        //     var callbackAuto = InteractionCallback.Autocomplete([new("Dog", "dog"), new("Cat", "cat")]);
        //     var callback = InteractionCallback.DeferredMessage();
        //     await RespondAsync(callback);
        //     await Task.Delay(5000);
        //     await ModifyResponseAsync(message => message.Content = $"Você digitou: {input}");
        // }
        // [UserCommand("ID")]
        // public static string Id(User user) => user.Id.ToString();

        // [MessageCommand("Timestamp")]
        // public static string Timestamp(RestMessage message) => message.CreatedAt.ToString();
    }
}
