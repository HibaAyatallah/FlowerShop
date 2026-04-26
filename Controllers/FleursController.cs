using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FleurShop.Data;
using FleurShop.Models;

namespace FleurShop.Controllers
{
    public class FleursController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FleursController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Fleurs
        public async Task<IActionResult> Index(string searchString, string categorie)
        {
            var fleurs = from f in _context.Fleurs
                         select f;

            if (!string.IsNullOrEmpty(searchString))
            {
                fleurs = fleurs.Where(f => f.Nom.Contains(searchString) || 
                                          f.Description.Contains(searchString));
            }

            if (!string.IsNullOrEmpty(categorie))
            {
                fleurs = fleurs.Where(f => f.Categorie == categorie);
            }

            ViewBag.Categories = await _context.Fleurs
                .Select(f => f.Categorie)
                .Distinct()
                .ToListAsync();

            return View(await fleurs.Where(f => f.Disponible).ToListAsync());
        }

        // GET: Fleurs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fleur = await _context.Fleurs
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (fleur == null)
            {
                return NotFound();
            }

            return View(fleur);
        }

        // GET: Fleurs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Fleurs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nom,Description,Prix,Categorie,Stock,ImageUrl,Disponible")] Fleur fleur)
        {
            if (ModelState.IsValid)
            {
                fleur.DateAjout = DateTime.Now;
                _context.Add(fleur);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Fleur ajoutée avec succès!";
                return RedirectToAction(nameof(Index));
            }
            return View(fleur);
        }

        // GET: Fleurs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fleur = await _context.Fleurs.FindAsync(id);
            if (fleur == null)
            {
                return NotFound();
            }
            return View(fleur);
        }

        // POST: Fleurs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Description,Prix,Categorie,Stock,ImageUrl,Disponible,DateAjout")] Fleur fleur)
        {
            if (id != fleur.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(fleur);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Fleur modifiée avec succès!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FleurExists(fleur.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(fleur);
        }

        // GET: Fleurs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fleur = await _context.Fleurs
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (fleur == null)
            {
                return NotFound();
            }

            return View(fleur);
        }

        // POST: Fleurs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var fleur = await _context.Fleurs.FindAsync(id);
            if (fleur != null)
            {
                _context.Fleurs.Remove(fleur);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Fleur supprimée avec succès!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool FleurExists(int id)
        {
            return _context.Fleurs.Any(e => e.Id == id);
        }
    }
}
