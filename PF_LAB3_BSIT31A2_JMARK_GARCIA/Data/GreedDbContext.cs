using Microsoft.EntityFrameworkCore;
using PF_LAB3_BSIT31A2_JMARK_GARCIA.Models;

namespace PF_LAB3_BSIT31A2_JMARK_GARCIA.Data
{
    public class GreedDbContext : DbContext
    {
        public GreedDbContext(DbContextOptions<GreedDbContext> options)
            : base(options)
        {
        }

        public DbSet<Card> Cards { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Seed initial data
            builder.Entity<Card>().HasData(
                new Card
                {
                    Id = 1,
                    Name = "Gon Freecss",
                    Rarity = "SSR",
                    Description = "A determined young hunter with incredible potential",
                    CharacterName = "Gon Freecss",
                    ImageUrl = "/images/gon.jpg",
                    CardNumber = 001,
                    AttackPower = 95,
                    DefensePower = 85,
                    SpecialAbility = "Jajanken - Rock Paper Scissors attack",
                    DateCreated = DateTime.Now
                },
                new Card
                {
                    Id = 2,
                    Name = "Killua Zoldyck",
                    Rarity = "SSR",
                    Description = "A skilled assassin from the Zoldyck family",
                    CharacterName = "Killua Zoldyck",
                    ImageUrl = "/images/killua.jpg",
                    CardNumber = 002,
                    AttackPower = 90,
                    DefensePower = 90,
                    SpecialAbility = "Lightning Palm - Electric attack",
                    DateCreated = DateTime.Now
                },
                new Card
                {
                    Id = 3,
                    Name = "Kurapika",
                    Rarity = "SSR",
                    Description = "A skilled hunter seeking revenge for his clan",
                    CharacterName = "Kurapika",
                    ImageUrl = "/images/kurapika.jpg",
                    CardNumber = 003,
                    AttackPower = 88,
                    DefensePower = 92,
                    SpecialAbility = "Chain Jail - Binding chains",
                    DateCreated = DateTime.Now
                },
                new Card
                {
                    Id = 4,
                    Name = "Leorio Paradinight",
                    Rarity = "SR",
                    Description = "A medical student with a strong sense of justice",
                    CharacterName = "Leorio Paradinight",
                    ImageUrl = "/images/leorio.jpg",
                    CardNumber = 004,
                    AttackPower = 75,
                    DefensePower = 80,
                    SpecialAbility = "Medical Knowledge - Healing abilities",
                    DateCreated = DateTime.Now
                },
                new Card
                {
                    Id = 5,
                    Name = "Hisoka Morow",
                    Rarity = "SSR",
                    Description = "A mysterious and powerful magician",
                    CharacterName = "Hisoka Morow",
                    ImageUrl = "/images/hisoka.jpg",
                    CardNumber = 005,
                    AttackPower = 98,
                    DefensePower = 88,
                    SpecialAbility = "Bungee Gum - Elastic Nen ability",
                    DateCreated = DateTime.Now
                }
            );
        }
    }
}
