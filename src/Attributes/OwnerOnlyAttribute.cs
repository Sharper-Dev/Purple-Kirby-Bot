using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NetCord;
using NetCord.Services;
using NetCord.Services.ApplicationCommands;

namespace PurpleKirbyBot.Attributes
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class OwnerOnlyAttribute : PreconditionAttribute<ApplicationCommandContext>
    {
        public override async ValueTask<PreconditionResult> EnsureCanExecuteAsync(ApplicationCommandContext context, IServiceProvider? serviceProvider)
        {
            var configuration = serviceProvider?.GetService<IConfiguration>();
            var ownerIdString = configuration?["Bot:OwnerId"];

            if (!ulong.TryParse(ownerIdString, out var ownerId) || ownerId == 0)
            {
                return await ValueTask.FromResult(PreconditionResult.Fail("OwnerId não configurado corretamente."));
            }
            
            if (context.User.Id == ownerId) return await ValueTask.FromResult(PreconditionResult.Success);
            return await ValueTask.FromResult(PreconditionResult.Fail("Acesso negado. Apenas o dono do bot pode executar este comando."));
        }
    }
}