using Microsoft.EntityFrameworkCore;
using PurpleKirbyBot.Database;
using PurpleKirbyBot.Models;

namespace PurpleKirbyBot.Services
{
    public class CurrencyService(BotDatabase db)
    {
        public async Task SetUserStars(ulong userId, int starsCount)
        {
            var userInfo = await GetOrCreateAsync(userId);
            userInfo.Stars = starsCount;
            await db.SaveChangesAsync();
        }

        public async Task<bool> CheckDaily(ulong userId)
        {
            var userInfo = await GetOrCreateAsync(userId);
            var now = DateTime.UtcNow;

            return (now - userInfo.LastDailyClaimed).TotalHours >= 24;
        }

        public async Task<DateTime> GetLastDailyClaimed(ulong userId)
        {
            var userInfo = await GetOrCreateAsync(userId);
            return userInfo.LastDailyClaimed;
        }

        public async Task<int> GiveDailyReward(ulong userId)
        {
            var userInfo = await GetOrCreateAsync(userId);
            userInfo.Stars += 1000;
            userInfo.LastDailyClaimed = DateTime.UtcNow;
            await db.SaveChangesAsync();
            return userInfo.Stars;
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
                    LastDailyClaimed = DateTime.UnixEpoch
                };
                db.UserInfos.Add(userInfo);
                try
                {
                    await db.SaveChangesAsync();
                }
                catch (DbUpdateException)
                {
                    db.Entry(userInfo).State = EntityState.Detached;
                    return await db.UserInfos.FindAsync(userId) ?? throw new InvalidOperationException("Failed to create or retrieve user info.");
                }
            }
            return userInfo;
        }

        public async Task SendStars(ulong senderId, ulong receiverId, int amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Amount must be greater than zero.", nameof(amount));
            }
            if (senderId == receiverId)
            {
                throw new InvalidOperationException("Sender and receiver cannot be the same user.");
            }
            
            var sender = await GetOrCreateAsync(senderId);
            var receiver = await GetOrCreateAsync(receiverId);
            if (sender.Stars < amount)
            {
                throw new InvalidOperationException("Sender does not have enough stars.");
            }
            sender.Stars -= amount;
            receiver.Stars += amount;
            await db.SaveChangesAsync();
        }

        public async Task<int> GetUserStars(ulong userId)
        {
            var userInfo = await GetOrCreateAsync(userId);

            return userInfo.Stars;
        }
    }
}