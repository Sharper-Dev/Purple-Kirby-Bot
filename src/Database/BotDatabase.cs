using Microsoft.EntityFrameworkCore;
using PurpleKirbyBot.Models;

namespace PurpleKirbyBot.Database
{
    public class BotDatabase : DbContext
    {
        public BotDatabase(DbContextOptions<BotDatabase> options) : base(options)
        {
        }
        public DbSet<UserInfo> UserInfos { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserInfo>(entity => {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Id)
                    .ValueGeneratedNever()
                    .HasConversion<long>();
                entity.Property(u => u.Stars).HasDefaultValue(0);
            });
        }
    }
}