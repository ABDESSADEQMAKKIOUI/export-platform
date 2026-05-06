using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlateformeExport.Data;

namespace PlateformeExport.Controllers;

[Authorize(Roles = "Commercial,Logisticien")]
public class DashboardController : Controller
{
    private readonly AppDbContext _context;

    public DashboardController(AppDbContext context)
    {
        _context = context;
    }

    [Authorize(Roles = "Commercial")]
    public async Task<IActionResult> Commercial()
    {
        var commandes = await _context.Commandes
            .Include(c => c.Utilisateur)
            .Include(c => c.CommandeLignes)
            .OrderByDescending(c => c.DateCommande)
            .ToListAsync();

        ViewBag.TotalCommandes    = commandes.Count;
        ViewBag.AValiderStock     = commandes.Count(c => c.Statut == "Demande reçue");
        ViewBag.EnAttenteCotation = commandes.Count(c => c.Statut == "Tarifs demandés");
        ViewBag.AEnvoyerOffre     = commandes.Count(c => c.Statut == "Cotation reçue");
        ViewBag.APreparerDocs     = commandes.Count(c => c.Statut == "Confirmée");
        ViewBag.Expediees         = commandes.Count(c => c.Statut == "Expédiée");
        ViewBag.Rejetees          = commandes.Count(c => c.Statut == "Rejetée");
        ViewBag.ChiffreAffaires   = commandes
            .Where(c => c.PrixOffert.HasValue && c.Statut != "Rejetée")
            .Sum(c => c.PrixOffert ?? 0);
        ViewBag.NbDemandes = await _context.DemandesExports.CountAsync();

        var commandesUrgentes = commandes
            .Where(c => c.Statut == "Demande reçue" || c.Statut == "Cotation reçue")
            .Take(8)
            .ToList();

        return View(commandesUrgentes);
    }

    [Authorize(Roles = "Logisticien")]
    public async Task<IActionResult> Logisticien()
    {
        var commandes = await _context.Commandes
            .Include(c => c.Utilisateur)
            .Include(c => c.CommandeLignes)
            .Include(c => c.Transitaire)
            .OrderByDescending(c => c.DateCommande)
            .ToListAsync();

        ViewBag.ACotation          = commandes.Count(c => c.Statut == "Tarifs demandés");
        ViewBag.AExpedier          = commandes.Count(c => c.Statut == "Documents préparés");
        ViewBag.Expediees          = commandes.Count(c => c.Statut == "Expédiée");
        ViewBag.NbCotations        = await _context.Cotations.CountAsync();
        ViewBag.NbTransitaires     = await _context.Transitaires.CountAsync();
        ViewBag.TransitairesOccupes = commandes
            .Where(c => c.TransitaireId.HasValue && c.Statut != "Expédiée" && c.Statut != "Rejetée")
            .Select(c => c.TransitaireId!.Value)
            .Distinct()
            .Count();

        var commandesUrgentes = commandes
            .Where(c => c.Statut == "Tarifs demandés" || c.Statut == "Documents préparés")
            .Take(8)
            .ToList();

        return View(commandesUrgentes);
    }
}
