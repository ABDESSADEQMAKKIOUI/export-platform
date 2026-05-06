// ============================================================
// CONTROLLER : ClientsController
// RÔLE : Gestion CRUD des clients (Créer, Lire, Modifier, Supprimer)
//        + Recherche et pagination sur la liste
// ACCÈS : Admin et Commercial
// ============================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlateformeExport.Data;
using PlateformeExport.Models;

namespace PlateformeExport.Controllers;

// Seuls l'Admin et le Commercial peuvent gérer les clients
[Authorize(Roles = "Admin,Commercial")]
public class ClientsController : Controller
{
    // Contexte Entity Framework = accès à la base de données
    private readonly AppDbContext _context;

    public ClientsController(AppDbContext context)
    {
        _context = context;
    }

    // ─── LISTE DES CLIENTS (avec recherche et pagination) ────────────────────
    // Répond à : GET /Clients/Index?search=...&page=...
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        // Nombre de clients affichés par page
        const int pageSize = 8;

        // On commence par récupérer tous les clients (requête LINQ non exécutée)
        var query = _context.Clients.AsQueryable();

        // Si l'utilisateur a tapé quelque chose dans la barre de recherche
        if (!string.IsNullOrWhiteSpace(search))
        {
            // Filtrer par nom OU email OU pays (Contains = LIKE '%...%' en SQL)
            query = query.Where(c =>
                c.Nom.Contains(search) ||
                c.Email.Contains(search) ||
                c.Pays.Contains(search));
        }

        // Passer les infos à la vue pour afficher la barre de recherche et la pagination
        ViewBag.Search     = search;
        ViewBag.Page       = page;
        ViewBag.TotalPages = (int)Math.Ceiling(await query.CountAsync() / (double)pageSize);

        // Exécuter la requête : trier + paginer + récupérer depuis la BDD
        var clients = await query
            .OrderBy(c => c.Nom)
            .Skip((page - 1) * pageSize) // Sauter les pages précédentes
            .Take(pageSize)              // Prendre seulement 8 clients
            .ToListAsync();

        return View(clients);
    }

    // ─── DÉTAILS D'UN CLIENT ─────────────────────────────────────────────────
    // Répond à : GET /Clients/Details/5
    public async Task<IActionResult> Details(int id)
    {
        // FindAsync cherche par clé primaire (le plus rapide)
        var client = await _context.Clients.FindAsync(id);

        // Si aucun client trouvé avec cet id → erreur 404
        if (client == null) return NotFound();

        return View(client);
    }

    // ─── FORMULAIRE DE CRÉATION (GET) ────────────────────────────────────────
    // Répond à : GET /Clients/Create → affiche le formulaire vide
    public IActionResult Create() => View();

    // ─── ENREGISTREMENT DU NOUVEAU CLIENT (POST) ─────────────────────────────
    // Répond à : POST /Clients/Create (soumission du formulaire)
    [HttpPost]
    [ValidateAntiForgeryToken] // Protection CSRF
    public async Task<IActionResult> Create(Client model)
    {
        // ModelState.IsValid vérifie les règles de validation du modèle (Required, MaxLength...)
        if (ModelState.IsValid)
        {
            // Ajouter le nouveau client dans le contexte EF (en mémoire)
            _context.Clients.Add(model);

            // Exécuter le INSERT SQL dans la base de données
            await _context.SaveChangesAsync();

            // Rediriger vers la liste après création
            return RedirectToAction(nameof(Index));
        }

        // Si le formulaire a des erreurs, réafficher le formulaire avec les erreurs
        return View(model);
    }

    // ─── FORMULAIRE DE MODIFICATION (GET) ────────────────────────────────────
    // Répond à : GET /Clients/Edit/5 → affiche le formulaire pré-rempli
    public async Task<IActionResult> Edit(int id)
    {
        var client = await _context.Clients.FindAsync(id);
        if (client == null) return NotFound();
        return View(client);
    }

    // ─── ENREGISTREMENT DE LA MODIFICATION (POST) ────────────────────────────
    // Répond à : POST /Clients/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Client model)
    {
        // Vérification de sécurité : l'id de l'URL doit correspondre au modèle
        if (id != model.ClientId) return NotFound();

        if (ModelState.IsValid)
        {
            // Update() marque toutes les propriétés comme modifiées → UPDATE SQL
            _context.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(model);
    }

    // ─── PAGE DE CONFIRMATION DE SUPPRESSION (GET) ───────────────────────────
    // Répond à : GET /Clients/Delete/5 → affiche la page de confirmation
    public async Task<IActionResult> Delete(int id)
    {
        var client = await _context.Clients.FindAsync(id);
        if (client == null) return NotFound();
        return View(client);
    }

    // ─── SUPPRESSION CONFIRMÉE (POST) ────────────────────────────────────────
    // Répond à : POST /Clients/Delete/5 (bouton confirmer cliqué)
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var client = await _context.Clients.FindAsync(id);
        if (client != null)
        {
            // Remove() marque l'entité pour suppression → DELETE SQL
            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
