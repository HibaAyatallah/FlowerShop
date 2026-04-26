using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FleurShop.Data;
using FleurShop.Models;

namespace FleurShop.Controllers
{
    public class PanierController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public PanierController(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        private string GetSessionId()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            var sessionId = session?.GetString("SessionId");
            
            if (string.IsNullOrEmpty(sessionId))
            {
                sessionId = Guid.NewGuid().ToString();
                session?.SetString("SessionId", sessionId);
            }
            
            return sessionId;
        }

        // GET: Panier
        public async Task<IActionResult> Index()
        {
            var sessionId = GetSessionId();
            var panierItems = await _context.PanierItems
                .Include(p => p.Fleur)
                .Where(p => p.SessionId == sessionId)
                .ToListAsync();

            ViewBag.Total = panierItems.Sum(p => p.SousTotal);
            return View(panierItems);
        }

        // POST: Panier/Ajouter
        [HttpPost]
        public async Task<IActionResult> Ajouter(int fleurId, int quantite = 1)
        {
            var fleur = await _context.Fleurs.FindAsync(fleurId);
            
            if (fleur == null || !fleur.Disponible || fleur.Stock < quantite)
            {
                TempData["Error"] = "Produit non disponible ou stock insuffisant";
                return RedirectToAction("Index", "Fleurs");
            }

            var sessionId = GetSessionId();
            var panierItem = await _context.PanierItems
                .FirstOrDefaultAsync(p => p.SessionId == sessionId && p.FleurId == fleurId);

            if (panierItem != null)
            {
                // Mise à jour de la quantité
                panierItem.Quantite += quantite;
                if (panierItem.Quantite > fleur.Stock)
                {
                    panierItem.Quantite = fleur.Stock;
                    TempData["Warning"] = "Quantité ajustée selon le stock disponible";
                }
            }
            else
            {
                // Création d'un nouveau item
                panierItem = new PanierItem
                {
                    FleurId = fleurId,
                    Quantite = quantite,
                    PrixUnitaire = fleur.Prix,
                    SessionId = sessionId
                };
                _context.PanierItems.Add(panierItem);
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Produit ajouté au panier!";
            return RedirectToAction(nameof(Index));
        }

        // POST: Panier/MettreAJourQuantite
        [HttpPost]
        public async Task<IActionResult> MettreAJourQuantite(int id, int quantite)
        {
            var sessionId = GetSessionId();
            var panierItem = await _context.PanierItems
                .Include(p => p.Fleur)
                .FirstOrDefaultAsync(p => p.Id == id && p.SessionId == sessionId);

            if (panierItem == null)
            {
                return NotFound();
            }

            if (quantite <= 0)
            {
                _context.PanierItems.Remove(panierItem);
            }
            else if (panierItem.Fleur != null && quantite <= panierItem.Fleur.Stock)
            {
                panierItem.Quantite = quantite;
            }
            else
            {
                TempData["Error"] = "Quantité invalide ou stock insuffisant";
                return RedirectToAction(nameof(Index));
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Panier mis à jour!";
            return RedirectToAction(nameof(Index));
        }

        // POST: Panier/Supprimer
        [HttpPost]
        public async Task<IActionResult> Supprimer(int id)
        {
            var sessionId = GetSessionId();
            var panierItem = await _context.PanierItems
                .FirstOrDefaultAsync(p => p.Id == id && p.SessionId == sessionId);

            if (panierItem != null)
            {
                _context.PanierItems.Remove(panierItem);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Produit retiré du panier!";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Panier/Vider
        [HttpPost]
        public async Task<IActionResult> Vider()
        {
            var sessionId = GetSessionId();
            var panierItems = await _context.PanierItems
                .Where(p => p.SessionId == sessionId)
                .ToListAsync();

            _context.PanierItems.RemoveRange(panierItems);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Panier vidé!";
            return RedirectToAction(nameof(Index));
        }

        // GET: Panier/Commander
        public async Task<IActionResult> Commander()
        {
            var sessionId = GetSessionId();
            var panierItems = await _context.PanierItems
                .Include(p => p.Fleur)
                .Where(p => p.SessionId == sessionId)
                .ToListAsync();

            if (!panierItems.Any())
            {
                TempData["Error"] = "Votre panier est vide";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Total = panierItems.Sum(p => p.SousTotal);
            ViewBag.PanierItems = panierItems;
            return View(new Commande());
        }

        // POST: Panier/Commander
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Commander([Bind("NomClient,Email,Telephone,AdresseLivraison")] Commande commande)
        {
            var sessionId = GetSessionId();
            var panierItems = await _context.PanierItems
                .Include(p => p.Fleur)
                .Where(p => p.SessionId == sessionId)
                .ToListAsync();

            if (!panierItems.Any())
            {
                TempData["Error"] = "Votre panier est vide";
                return RedirectToAction(nameof(Index));
            }

            if (ModelState.IsValid)
            {
                // Créer la commande
                commande.MontantTotal = panierItems.Sum(p => p.SousTotal);
                commande.DateCommande = DateTime.Now;
                commande.Statut = "En attente";

                // Ajouter les items de commande
                foreach (var panierItem in panierItems)
                {
                    if (panierItem.Fleur != null)
                    {
                        commande.Items.Add(new CommandeItem
                        {
                            FleurId = panierItem.FleurId,
                            Quantite = panierItem.Quantite,
                            PrixUnitaire = panierItem.PrixUnitaire
                        });

                        // Mettre à jour le stock
                        panierItem.Fleur.Stock -= panierItem.Quantite;
                    }
                }

                _context.Commandes.Add(commande);
                
                // Vider le panier
                _context.PanierItems.RemoveRange(panierItems);
                
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Commande #{commande.Id} passée avec succès!";
                return RedirectToAction("Confirmation", new { id = commande.Id });
            }

            ViewBag.Total = panierItems.Sum(p => p.SousTotal);
            ViewBag.PanierItems = panierItems;
            return View(commande);
        }

        // GET: Panier/Confirmation
        public async Task<IActionResult> Confirmation(int id)
        {
            var commande = await _context.Commandes
                .Include(c => c.Items)
                .ThenInclude(i => i.Fleur)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (commande == null)
            {
                return NotFound();
            }

            return View(commande);
        }
    }
}
