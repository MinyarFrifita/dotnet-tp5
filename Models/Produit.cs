using System;
using System.ComponentModel.DataAnnotations;

namespace MonAppIdentity.Models
{
    public class Produit
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Nom { get; set; }

        [Required]
        public decimal Prix { get; set; }

        public string? Description { get; set; }
    }
}