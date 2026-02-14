using System.ComponentModel.DataAnnotations;
using MonAppIdentity.Models;

public class PanierParUser
{
    [Key]
    public Guid Id { get; set; }

    // Clé étrangère vers AspNetUsers
    public string ApplicationUserId { get; set; }  // utilisé dans le contrôleur

    // Clé étrangère vers Produit
    public Guid ProduitId { get; set; }

    // Navigation
    public Produit Produit { get; set; }           // utilisé pour Include()
}