using System.ComponentModel.DataAnnotations;

namespace PF_LAB3_BSIT31A2_JMARK_GARCIA.Models
{
    public class Card
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Card Name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Display(Name = "Rarity")]
        public string Rarity { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        [StringLength(100)]
        [Display(Name = "Character Name")]
        public string? CharacterName { get; set; }

        [StringLength(200)]
        [Display(Name = "Image URL")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Card Number")]
        public int? CardNumber { get; set; }

        [Display(Name = "Attack Power")]
        public int? AttackPower { get; set; }

        [Display(Name = "Defense Power")]
        public int? DefensePower { get; set; }

        [Display(Name = "Special Ability")]
        [StringLength(300)]
        public string? SpecialAbility { get; set; }

        [Display(Name = "Date Created")]
        public DateTime DateCreated { get; set; } = DateTime.Now;

        [Display(Name = "Date Modified")]
        public DateTime? DateModified { get; set; }
    }
}
