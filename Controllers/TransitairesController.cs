// ============================================================
// CONTROLLER : TransitairesController
// RÔLE : Gestion CRUD des transitaires (transporteurs)
//        + Recherche et pagination sur la liste
// ACCÈS : Admin et Logisticien
// ============================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlateformeExport.Data;
using PlateformeExport.Models;

namespace PlateformeExport.Controllers;

// L'Admin et le Logisticien peuvent gérer les transitaires
[Authorize(Roles = "Admin,Logisticien")]
public class TransitairesController : Controller
{
    // Contexte Entity Framework = accès à la base de données
    private readonly AppDbContext _context;

    public TransitairesController(AppDbContext context)
    {
        _context = context;
    }

    // ─── LISTE DES TRANSITAIRES (avec recherche et pagination) ───────────────
    // Répond à : GET /Transitaires/Index?search=...&page=...
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        // Nombre de transitaires affichés par page
        const int pageSize = 8;

        // Requête LINQ sur la table Transitaires
        var query = _context.Transitaires.AsQueryable();

        // Filtrage si une recherche est saisie
        if (!string.IsNullOrWhiteSpace(search))
        {
            // Chercher dans le nom OU le pays OU le contact
            query = query.Where(t =>
                t.Nom.Contains(search) ||
                t.Pays.Contains(search) ||
                t.Contact.Contains(search));
        }

        // Données passées à la vue pour la barre de recherche et les boutons de pagination
        ViewBag.Search     = search;
        ViewBag.Page       = page;
        ViewBag.TotalPages = (int)Math.Ceiling(await query.CountAsync() / (double)pageSize);

        // Exécuter la requête avec tri et pagination
        var transitaires = await query
            .OrderBy(t => t.Nom)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return View(transitaires);
    }

    // ─── DÉTAILS D'UN TRANSITAIRE ─────────────────────────────────────────────
    // Répond à : GET /Transitaires/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var t = await _context.Transitaires.FindAsync(id);
        if (t == null) return NotFound();
        return View(t);
    }

    // ─── FORMULAIRE D'AJOUT (GET) ─────────────────────────────────────────────
    // Répond à : GET /Transitaires/Create
    public IActionResult Create() => View();

    // ─── ENREGISTREMENT DU NOUVEAU TRANSITAIRE (POST) ────────────────────────
    // Répond à : POST /Transitaires/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Transitaire model)
    {
        if (ModelState.IsValid)
        {
            _context.Transitaires.Add(model);   // Ajouter en mémoire
            await _context.SaveChangesAsync();  // INSERT SQL
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    // ─── FORMULAIRE DE MODIFICATION (GET) ────────────────────────────────────
    // Répond à : GET /Transitaires/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var t = await _context.Transitaires.FindAsync(id);
        if (t == null) return NotFound();
        return View(t);
    }

    // ─── ENREGISTREMENT DE LA MODIFICATION (POST) ────────────────────────────
    // Répond à : POST /Transitaires/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Transitaire model)
    {
        if (id != model.TransitaireId) return NotFound();

        if (ModelState.IsValid)
        {
            _context.Update(model);             // UPDATE SQL
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    // ─── PAGE DE CONFIRMATION DE SUPPRESSION (GET) ───────────────────────────
    // Répond à : GET /Transitaires/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var t = await _context.Transitaires.FindAsync(id);
        if (t == null) return NotFound();
        return View(t);
    }

    // ─── SUPPRESSION CONFIRMÉE (POST) ────────────────────────────────────────
    // Répond à : POST /Transitaires/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var t = await _context.Transitaires.FindAsync(id);
        if (t != null)
        {
            _context.Transitaires.Remove(t);    // DELETE SQL
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
