using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PlateformeExport.Data;
using PlateformeExport.Models;

namespace PlateformeExport.Controllers;

[Authorize(Roles = "Logisticien")]
public class CotationsController : Controller
{
    private readonly AppDbContext _context;

    public CotationsController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var cotations = await _context.Cotations
            .Include(c => c.Demande).ThenInclude(d => d.Client)
            .Include(c => c.Transitaire)
            .OrderByDescending(c => c.DateCotation)
            .ToListAsync();
        return View(cotations);
    }

    public async Task<IActionResult> Details(int id)
    {
        var c = await _context.Cotations
            .Include(x => x.Demande).ThenInclude(d => d.Client)
            .Include(x => x.Transitaire)
            .Include(x => x.Commande).ThenInclude(cmd => cmd.Utilisateur)
            .Include(x => x.Commande).ThenInclude(cmd => cmd.CommandeLignes).ThenInclude(l => l.Produit)
            .Include(x => x.Commande).ThenInclude(cmd => cmd.Transitaire)
            .FirstOrDefaultAsync(x => x.CotationId == id);
        if (c == null) return NotFound();
        return View(c);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Demandes = new SelectList(
            await _context.DemandesExports.Include(d => d.Client).ToListAsync(),
            "DemandeId", "Client.Nom");
        ViewBag.Transitaires = new SelectList(await _context.Transitaires.ToListAsync(), "TransitaireId", "Nom");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Cotation model)
    {
        ModelState.Remove("Demande");
        ModelState.Remove("Transitaire");

        if (ModelState.IsValid)
        {
            model.DateCotation = DateTime.Now;
            _context.Cotations.Add(model);

            var demande = await _context.DemandesExports.FindAsync(model.DemandeId);
            if (demande != null) demande.Statut = "Cotation obtenue";

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Demandes = new SelectList(
            await _context.DemandesExports.Include(d => d.Client).ToListAsync(),
            "DemandeId", "Client.Nom", model.DemandeId);
        ViewBag.Transitaires = new SelectList(await _context.Transitaires.ToListAsync(), "TransitaireId", "Nom", model.TransitaireId);
        return View(model);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var c = await _context.Cotations.FindAsync(id);
        if (c == null) return NotFound();
        ViewBag.Demandes = new SelectList(
            await _context.DemandesExports.Include(d => d.Client).ToListAsync(),
            "DemandeId", "Client.Nom", c.DemandeId);
        ViewBag.Transitaires = new SelectList(await _context.Transitaires.ToListAsync(), "TransitaireId", "Nom", c.TransitaireId);
        return View(c);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Cotation model)
    {
        if (id != model.CotationId) return NotFound();

        var existing = await _context.Cotations.FindAsync(id);
        if (existing == null) return NotFound();

        existing.Prix = model.Prix;
        existing.Commentaire = model.Commentaire;
        existing.TransitaireId = model.TransitaireId;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var c = await _context.Cotations
            .Include(x => x.Demande)
            .Include(x => x.Transitaire)
            .FirstOrDefaultAsync(x => x.CotationId == id);
        if (c == null) return NotFound();
        return View(c);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var c = await _context.Cotations.FindAsync(id);
        if (c != null)
        {
            _context.Cotations.Remove(c);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
