using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PlateformeExport.Data;
using PlateformeExport.Models;

namespace PlateformeExport.Controllers;

[Authorize(Roles = "Commercial,Logisticien")]
public class DemandesExportController : Controller
{
    private readonly AppDbContext _context;

    public DemandesExportController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var role = User.FindFirstValue(ClaimTypes.Role);
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var query = _context.DemandesExports
            .Include(d => d.Client)
            .Include(d => d.Produit)
            .Include(d => d.Utilisateur)
            .AsQueryable();

        if (role == "Commercial")
            query = query.Where(d => d.UtilisateurId == userId);

        return View(await query.OrderByDescending(d => d.DateDemande).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var demande = await _context.DemandesExports
            .Include(d => d.Client)
            .Include(d => d.Produit)
            .Include(d => d.Utilisateur)
            .Include(d => d.Cotations).ThenInclude(c => c.Transitaire)
            .FirstOrDefaultAsync(d => d.DemandeId == id);

        if (demande == null) return NotFound();
        return View(demande);
    }

    [Authorize(Roles = "Commercial")]
    public async Task<IActionResult> Create()
    {
        ViewBag.Clients = new SelectList(await _context.Clients.ToListAsync(), "ClientId", "Nom");
        ViewBag.Produits = new SelectList(await _context.Produits.ToListAsync(), "ProduitId", "Designation");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Commercial")]
    public async Task<IActionResult> Create(DemandesExport model)
    {
        model.UtilisateurId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        model.DateDemande = DateTime.Now;
        model.Statut = "Créée";

        ModelState.Remove("Utilisateur");
        ModelState.Remove("Client");
        ModelState.Remove("Produit");

        if (ModelState.IsValid)
        {
            _context.DemandesExports.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Clients = new SelectList(await _context.Clients.ToListAsync(), "ClientId", "Nom", model.ClientId);
        ViewBag.Produits = new SelectList(await _context.Produits.ToListAsync(), "ProduitId", "Designation", model.ProduitId);
        return View(model);
    }

    [Authorize(Roles = "Commercial")]
    public async Task<IActionResult> Edit(int id)
    {
        var demande = await _context.DemandesExports.FindAsync(id);
        if (demande == null) return NotFound();
        ViewBag.Clients = new SelectList(await _context.Clients.ToListAsync(), "ClientId", "Nom", demande.ClientId);
        ViewBag.Produits = new SelectList(await _context.Produits.ToListAsync(), "ProduitId", "Designation", demande.ProduitId);
        return View(demande);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Commercial")]
    public async Task<IActionResult> Edit(int id, DemandesExport model)
    {
        if (id != model.DemandeId) return NotFound();

        var existing = await _context.DemandesExports.FindAsync(id);
        if (existing == null) return NotFound();

        existing.ClientId = model.ClientId;
        existing.ProduitId = model.ProduitId;
        existing.Quantite = model.Quantite;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Logisticien")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ObtenirCotation(int id)
    {
        var demande = await _context.DemandesExports.FindAsync(id);
        if (demande == null) return NotFound();

        var transitaire = await _context.Transitaires.FirstOrDefaultAsync();
        if (transitaire == null)
        {
            TempData["Error"] = "Aucun transitaire disponible. Veuillez en créer un d'abord.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var prix = Math.Round((decimal)(new Random().NextDouble() * 4500 + 500), 2);

        var cotation = new Cotation
        {
            DemandeId = id,
            TransitaireId = transitaire.TransitaireId,
            Prix = prix,
            DateCotation = DateTime.Now,
            Commentaire = $"Cotation simulée via {transitaire.Nom}"
        };

        demande.Statut = "Cotation obtenue";

        _context.Cotations.Add(cotation);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> Delete(int id)
    {
        var demande = await _context.DemandesExports
            .Include(d => d.Client)
            .Include(d => d.Produit)
            .FirstOrDefaultAsync(d => d.DemandeId == id);
        if (demande == null) return NotFound();
        return View(demande);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var demande = await _context.DemandesExports.FindAsync(id);
        if (demande != null)
        {
            _context.DemandesExports.Remove(demande);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
