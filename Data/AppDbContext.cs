using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MonAppIdentity.Models;

namespace MonAppIdentity.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Tables métier
        public DbSet<Produit> Produits { get; set; }
        public DbSet<PanierParUser> Paniers { get; set; }
    }
}