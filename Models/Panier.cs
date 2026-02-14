using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MonAppIdentity.Models
{
    public class Panier
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public string ApplicationUserId { get; set; } = string.Empty;

        [ForeignKey("ApplicationUserId")]
        public ApplicationUser? User { get; set; }

        public List<Produit> Produits { get; set; } = new List<Produit>();
    }
}