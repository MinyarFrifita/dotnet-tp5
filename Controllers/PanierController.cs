using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using MonAppIdentity.Data;
using MonAppIdentity.Models;
using Microsoft.EntityFrameworkCore;

namespace MonAppIdentity.Controllers
{
    public class PanierController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public PanierController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ========================================
        // 1️⃣ Liste les produits du panier
        // ========================================
        public IActionResult Index()
        {
            var userId = _userManager.GetUserId(User);

            // Récupère tous les produits du panier pour l'utilisateur connecté
            var panier = _context.Paniers
                                 .Include(p => p.Produit)
                                 .Where(p => p.ApplicationUserId == userId)
                                 .Select(p => p.Produit)
                                 .ToList();

            return View(panier);
        }

        // ========================================
        // 2️⃣ Liste tous les produits disponibles
        // ========================================
        public IActionResult Produits()
        {
            var produits = _context.Produits.ToList();
            return View(produits);
        }

        // ========================================
        // 3️⃣ Ajouter un produit au panier
        // ========================================
        public IActionResult Ajouter(Guid produitId)
        {
            var userId = _userManager.GetUserId(User);

            // Vérifier si le produit est déjà dans le panier
            var existe = _context.Paniers
                                 .Any(p => p.ApplicationUserId == userId && p.ProduitId == produitId);

            if (!existe)
            {
                var panier = new PanierParUser
                {
                    Id = Guid.NewGuid(),
                    ApplicationUserId = userId,
                    ProduitId = produitId
                };
                _context.Paniers.Add(panier);
                _context.SaveChanges();
                TempData["Message"] = "Produit ajouté au panier !";
            }
            else
            {
                TempData["Message"] = "Produit déjà dans le panier !";
            }

            return RedirectToAction("Produits");
        }

        // ========================================
        // 4️⃣ Supprimer un produit du panier
        // ========================================
        public IActionResult Supprimer(Guid produitId)
        {
            var userId = _userManager.GetUserId(User);

            var item = _context.Paniers
                               .FirstOrDefault(p => p.ApplicationUserId == userId && p.ProduitId == produitId);

            if (item != null)
            {
                _context.Paniers.Remove(item);
                _context.SaveChanges();
                TempData["Message"] = "Produit supprimé du panier.";
            }

            return RedirectToAction("Index");
        }
    }
}
