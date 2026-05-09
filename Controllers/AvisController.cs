using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestoManager_MariamGafsi_InesGardabbou.Models.RestosModel;

namespace RestoManager_MariamGafsi_InesGardabbou.Controllers
{
    public class AvisController : Controller
    {
        private readonly RestosDbContext _context;

        public AvisController(RestosDbContext context)
        {
            _context = context;
        }
        // GET: Avis
        public async Task<IActionResult> Index()
        {
            var avis = _context.Avis.Include(a => a.LeResto);
            return View(await avis.ToListAsync());
        }

        // G1 : Jointure via propriétés de navigation
        // Lister les avis pour chacun des restaurants
        public async Task<IActionResult> AvisParRestaurant()
        {
            var restaurants = await _context.Restaurants
                .Include(r => r.LesAvis)
                .ToListAsync();
            return View(restaurants);
        }

        // G2 : Jointure LINQ
        // Lister les avis d'un restaurant par son code
        public async Task<IActionResult> AvisParCode(int? code)
        {
            if (code == null)
            {
                ViewData["Restaurants"] = new SelectList(
                    _context.Restaurants, "CodeResto", "NomResto");
                return View(new List<Avis>());
            }

            var avis = await (from a in _context.Avis
                              join r in _context.Restaurants
                              on a.NumResto equals r.CodeResto
                              where r.CodeResto == code
                              select a).Include(a => a.LeResto).ToListAsync();

            ViewData["Restaurants"] = new SelectList(
                _context.Restaurants, "CodeResto", "NomResto", code);
            ViewData["CodeSelectionne"] = code;
            return View(avis);
        }

        // G3 : Jointure LINQ
        // Restaurants avec note moyenne >= 3.5
        public async Task<IActionResult> RestaurantsBonneNote()
        {
            var result = await (from r in _context.Restaurants
                                join a in _context.Avis
                                on r.CodeResto equals a.NumResto
                                group a by new { r.CodeResto, r.NomResto, r.Ville } into g
                                where g.Average(x => x.Note) >= 3.5
                                select new
                                {
                                    g.Key.CodeResto,
                                    g.Key.NomResto,
                                    g.Key.Ville,
                                    MoyenneNote = g.Average(x => x.Note)
                                }).ToListAsync();

            // On convertit en liste de type dynamique pour la vue
            ViewData["Resultats"] = result;
            return View(result);
        }

        // GET: Avis/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var avis = await _context.Avis
                .Include(a => a.LeResto)
                .FirstOrDefaultAsync(m => m.CodeAvis == id);
            if (avis == null) return NotFound();
            return View(avis);
        }

        // GET: Avis/Create?numResto=5
        public IActionResult Create(int? numResto)
        {
            ViewData["NumResto"] = new SelectList(
                _context.Restaurants, "CodeResto", "NomResto", numResto);

            var avis = new Avis();
            if (numResto.HasValue)
                avis.NumResto = numResto.Value; // pré-sélectionne le resto

            return View(avis);
        }

        // POST: Avis/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("CodeAvis,NomPersonne,Note,Commentaire,NumResto")] Avis avis)
        {
            if (ModelState.IsValid)
            {
                _context.Add(avis);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["NumResto"] = new SelectList(
                _context.Restaurants, "CodeResto", "NomResto", avis.NumResto);
            return View(avis);
        }

        // GET: Avis/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var avis = await _context.Avis.FindAsync(id);
            if (avis == null) return NotFound();
            ViewData["NumResto"] = new SelectList(
                _context.Restaurants, "CodeResto", "NomResto", avis.NumResto);
            return View(avis);
        }

        // POST: Avis/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("CodeAvis,NomPersonne,Note,Commentaire,NumResto")] Avis avis)
        {
            if (id != avis.CodeAvis) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(avis);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Avis.Any(e => e.CodeAvis == avis.CodeAvis))
                        return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["NumResto"] = new SelectList(
                _context.Restaurants, "CodeResto", "NomResto", avis.NumResto);
            return View(avis);
        }

        // GET: Avis/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var avis = await _context.Avis
                .Include(a => a.LeResto)
                .FirstOrDefaultAsync(m => m.CodeAvis == id);
            if (avis == null) return NotFound();
            return View(avis);
        }

        // POST: Avis/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var avis = await _context.Avis.FindAsync(id);
            if (avis != null)
                _context.Avis.Remove(avis);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}