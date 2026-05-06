using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PlateformeExport.Data;
using PlateformeExport.Models;

namespace PlateformeExport.Controllers;

[Authorize(Roles = "Client,Commercial,Logisticien")]
public class CommandesController : Controller
{
    private readonly AppDbContext _context;

    public CommandesController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? search, string? statut, int page = 1)
    {
        const int pageSize = 10;
        var role   = User.FindFirstValue(ClaimTypes.Role);
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var query = _context.Commandes
            .Include(c => c.Utilisateur)
            .Include(c => c.CommandeLignes)
            .AsQueryable();

        if (role == "Client")
            query = query.Where(c => c.UtilisateurId == userId);

        if (role == "Logisticien")
            query = query.Where(c =>
                c.Statut == "Tarifs demandés"    ||
                c.Statut == "Cotation reçue"     ||
                c.Statut == "Offre envoyée"      ||
                c.Statut == "Confirmée"          ||
                c.Statut == "Documents préparés" ||
                c.Statut == "Expédiée");

        if (!string.IsNullOrWhiteSpace(statut))
            query = query.Where(c => c.Statut == statut);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(c =>
                c.Utilisateur!.Nom.Contains(search)   ||
                c.Utilisateur.Prenom.Contains(search) ||
                c.CommandeId.ToString().Contains(search));

        ViewBag.Search     = search;
        ViewBag.Statut     = statut;
        ViewBag.Page       = page;
        ViewBag.TotalPages = (int)Math.Ceiling(await query.CountAsync() / (double)pageSize);

        return View(await query.OrderByDescending(c => c.DateCommande)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var commande = await _context.Commandes
            .Include(c => c.Utilisateur)
            .Include(c => c.Transitaire)
            .Include(c => c.CommandeLignes).ThenInclude(l => l.Produit)
            .FirstOrDefaultAsync(c => c.CommandeId == id);

        if (commande == null) return NotFound();

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (User.IsInRole("Client") && commande.UtilisateurId != userId)
            return Forbid();

        ViewBag.Cotation  = await _context.Cotations
            .Include(co => co.Transitaire)
            .FirstOrDefaultAsync(co => co.CommandeId == id);

        ViewBag.Historique = await _context.HistoriqueCommandes
            .Where(h => h.CommandeId == id)
            .OrderBy(h => h.DateModification)
            .ToListAsync();

        if (User.IsInRole("Logisticien") && commande.Statut == "Documents préparés")
        {
            var busyIds = await _context.Commandes
                .Where(c => c.TransitaireId.HasValue
                         && c.Statut != "Expédiée"
                         && c.Statut != "Rejetée"
                         && c.CommandeId != id)
                .Select(c => c.TransitaireId!.Value)
                .ToListAsync();

            ViewBag.Transitaires       = await _context.Transitaires.ToListAsync();
            ViewBag.BusyTransitaireIds = busyIds;
        }

        return View(commande);
    }

    public async Task<IActionResult> Print(int id)
    {
        var commande = await _context.Commandes
            .Include(c => c.Utilisateur)
            .Include(c => c.Transitaire)
            .Include(c => c.CommandeLignes).ThenInclude(l => l.Produit)
            .FirstOrDefaultAsync(c => c.CommandeId == id);

        if (commande == null) return NotFound();

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (User.IsInRole("Client") && commande.UtilisateurId != userId)
            return Forbid();

        ViewBag.Historique = await _context.HistoriqueCommandes
            .Where(h => h.CommandeId == id)
            .OrderBy(h => h.DateModification)
            .ToListAsync();

        return View(commande);
    }

    [Authorize(Roles = "Client")]
    public async Task<IActionResult> Create()
    {
        await PopulateProduits();
        return View(new CommandeCreateViewModel { Lignes = new List<LigneVM> { new() } });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Client")]
    public async Task<IActionResult> Create(CommandeCreateViewModel vm)
    {
        vm.Lignes.RemoveAll(l => l.ProduitId == 0);
        if (!vm.Lignes.Any())
            ModelState.AddModelError("", "Veuillez ajouter au moins un produit.");

        if (ModelState.IsValid)
        {
            var commande = new Commande
            {
                UtilisateurId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
                DateCommande  = DateTime.Now,
                Statut        = "Demande reçue"
            };
            foreach (var l in vm.Lignes)
                commande.CommandeLignes.Add(new CommandeLigne { ProduitId = l.ProduitId, Quantite = l.Quantite });

            _context.Commandes.Add(commande);
            await _context.SaveChangesAsync();
            await LogHistorique(commande.CommandeId, null, "Demande reçue");
            await _context.SaveChangesAsync();

            TempData["Success"] = "Votre demande de cotation a été soumise avec succès.";
            return RedirectToAction(nameof(Index));
        }

        await PopulateProduits();
        return View(vm);
    }

    [Authorize(Roles = "Commercial"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ValiderStock(int id, string? commentaire)
    {
        var c = await _context.Commandes.FindAsync(id);
        if (c == null) return NotFound();
        var ancien = c.Statut;
        c.Statut = "Stock vérifié";
        c.CommentaireCommercial = commentaire;
        await LogHistorique(id, ancien, c.Statut);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Roles = "Commercial"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DemanderTarifs(int id)
    {
        var c = await _context.Commandes.FindAsync(id);
        if (c == null) return NotFound();
        var ancien = c.Statut;
        c.Statut = "Tarifs demandés";
        await LogHistorique(id, ancien, c.Statut);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Demande de tarifs envoyée au logisticien.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Roles = "Logisticien"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SoumettreCotation(int id, decimal prixTransport, string? commentaireTransport)
    {
        var c = await _context.Commandes.FindAsync(id);
        if (c == null) return NotFound();
        var ancien = c.Statut;
        c.PrixTransport        = prixTransport;
        c.CommentaireTransport = commentaireTransport;
        c.Statut               = "Cotation reçue";
        _context.Cotations.Add(new Cotation
        {
            CommandeId   = id,
            Prix         = prixTransport,
            Commentaire  = commentaireTransport,
            DateCotation = DateTime.Now
        });
        await LogHistorique(id, ancien, c.Statut);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Cotation transport soumise au commercial.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Roles = "Commercial"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EnvoyerOffre(int id, decimal prixOffert, string? commentaireOffre)
    {
        var c = await _context.Commandes.FindAsync(id);
        if (c == null) return NotFound();
        var ancien = c.Statut;
        c.PrixOffert       = prixOffert;
        c.CommentaireOffre = commentaireOffre;
        c.Statut           = "Offre envoyée";
        await LogHistorique(id, ancien, c.Statut);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Offre envoyée au client.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Roles = "Client"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmerCommande(int id)
    {
        var c = await _context.Commandes.FindAsync(id);
        if (c == null) return NotFound();
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (c.UtilisateurId != userId) return Forbid();
        var ancien = c.Statut;
        c.Statut = "Confirmée";
        await LogHistorique(id, ancien, c.Statut);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Commande confirmée. Merci !";
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Roles = "Client"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RejeterCommande(int id)
    {
        var c = await _context.Commandes.FindAsync(id);
        if (c == null) return NotFound();
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (c.UtilisateurId != userId) return Forbid();
        var ancien = c.Statut;
        c.Statut = "Rejetée";
        await LogHistorique(id, ancien, c.Statut);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Roles = "Commercial"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> PreparerDocuments(int id)
    {
        var c = await _context.Commandes.FindAsync(id);
        if (c == null) return NotFound();
        var ancien = c.Statut;
        c.Statut = "Documents préparés";
        await LogHistorique(id, ancien, c.Statut);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Documents marqués comme préparés.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Roles = "Logisticien"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarquerExpedition(int id, int transitaireId)
    {
        var c = await _context.Commandes.FindAsync(id);
        if (c == null) return NotFound();

        var isBusy = await _context.Commandes.AnyAsync(x =>
            x.TransitaireId == transitaireId &&
            x.Statut != "Expédiée" &&
            x.Statut != "Rejetée" &&
            x.CommandeId != id);

        if (isBusy)
        {
            TempData["Error"] = "Ce transitaire est déjà affecté à une commande en cours.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var ancien      = c.Statut;
        c.TransitaireId = transitaireId;
        c.Statut        = "Expédiée";

        var cotation = await _context.Cotations.FirstOrDefaultAsync(co => co.CommandeId == id);
        if (cotation != null) cotation.TransitaireId = transitaireId;

        await LogHistorique(id, ancien, c.Statut);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Commande marquée comme expédiée et transitaire assigné.";
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task PopulateProduits()
    {
        ViewBag.Produits = await _context.Produits
            .Select(p => new SelectListItem
            {
                Value = p.ProduitId.ToString(),
                Text  = $"{p.Designation} ({p.Reference})"
            }).ToListAsync();
    }

    private async Task LogHistorique(int commandeId, string? ancienStatut, string nouveauStatut)
    {
        _context.HistoriqueCommandes.Add(new HistoriqueCommande
        {
            CommandeId       = commandeId,
            AncienStatut     = ancienStatut,
            NouveauStatut    = nouveauStatut,
            ModifiePar       = User.Identity!.Name ?? "Système",
            DateModification = DateTime.Now
        });
        await Task.CompletedTask;
    }
}
