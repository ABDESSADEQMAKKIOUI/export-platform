// ============================================================
// CONTROLLER : ProduitsController
// RÔLE : Gestion CRUD du catalogue de produits
//        + Recherche et pagination sur la liste
// ACCÈS : Admin uniquement
// ============================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlateformeExport.Data;
using PlateformeExport.Models;

namespace PlateformeExport.Controllers;

// Seul l'Admin peut gérer les produits
[Authorize(Roles = "Admin")]
public class ProduitsController : Controller
{
    // Contexte Entity Framework = accès à la base de données
    private readonly AppDbContext _context;

    public ProduitsController(AppDbContext context)
    {
        _context = context;
    }

    // ─── LISTE DES PRODUITS (avec recherche et pagination) ───────────────────
    // Répond à : GET /Produits/Index?search=...&page=...
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        // Nombre de produits affichés par page
        const int pageSize = 8;

        // Requête LINQ sur la table Produits (pas encore exécutée)
        var query = _context.Produits.AsQueryable();

        // Appliquer le filtre si une recherche a été saisie
        if (!string.IsNullOrWhiteSpace(search))
        {
            // Chercher dans la désignation OU la référence du produit
            query = query.Where(p =>
                p.Designation.Contains(search) ||
                p.Reference.Contains(search));
        }

        // Données pour la vue : terme recherché, page actuelle, nombre total de pages
        ViewBag.Search     = search;
        ViewBag.Page       = page;
        ViewBag.TotalPages = (int)Math.Ceiling(await query.CountAsync() / (double)pageSize);

        // Exécuter : trier alphabétiquement + paginer + retourner la liste
        var produits = await query
            .OrderBy(p => p.Designation)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return View(produits);
    }

    // ─── DÉTAILS D'UN PRODUIT ────────────────────────────────────────────────
    // Répond à : GET /Produits/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var produit = await _context.Produits.FindAsync(id);
        if (produit == null) return NotFound();
        return View(produit);
    }

    // ─── FORMULAIRE D'AJOUT (GET) ────────────────────────────────────────────
    // Répond à : GET /Produits/Create → affiche le formulaire vide
    public IActionResult Create() => View();

    // ─── ENREGISTREMENT DU NOUVEAU PRODUIT (POST) ────────────────────────────
    // Répond à : POST /Produits/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Produit model)
    {
        if (ModelState.IsValid)
        {
            _context.Produits.Add(model);       // Ajouter en mémoire
            await _context.SaveChangesAsync();  // Exécuter INSERT SQL
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    // ─── FORMULAIRE DE MODIFICATION (GET) ────────────────────────────────────
    // Répond à : GET /Produits/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var produit = await _context.Produits.FindAsync(id);
        if (produit == null) return NotFound();
        return View(produit);
    }

    // ─── ENREGISTREMENT DE LA MODIFICATION (POST) ────────────────────────────
    // Répond à : POST /Produits/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Produit model)
    {
        if (id != model.ProduitId) return NotFound();

        if (ModelState.IsValid)
        {
            _context.Update(model);             // Marquer comme modifié
            await _context.SaveChangesAsync();  // Exécuter UPDATE SQL
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    // ─── PAGE DE CONFIRMATION DE SUPPRESSION (GET) ───────────────────────────
    // Répond à : GET /Produits/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var produit = await _context.Produits.FindAsync(id);
        if (produit == null) return NotFound();
        return View(produit);
    }

    // ─── SUPPRESSION CONFIRMÉE (POST) ────────────────────────────────────────
    // Répond à : POST /Produits/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var produit = await _context.Produits.FindAsync(id);
        if (produit != null)
        {
            _context.Produits.Remove(produit);  // Marquer pour suppression
            await _context.SaveChangesAsync();  // Exécuter DELETE SQL
        }
        return RedirectToAction(nameof(Index));
    }
}
