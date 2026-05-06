// ============================================================
// CONTROLLER : CommandesController
// RÔLE : Gère le workflow complet d'une commande d'export
//        en 8 étapes impliquant 3 rôles différents :
//
//  Étape 1 → Client    : Passer une commande
//  Étape 2 → Commercial: Valider le stock
//  Étape 3 → Commercial: Demander les tarifs au logisticien
//  Étape 4 → Logisticien: Soumettre la cotation transport
//  Étape 5 → Commercial: Envoyer l'offre au client
//  Étape 6 → Client    : Confirmer ou rejeter la commande
//  Étape 7 → Commercial: Préparer les documents
//  Étape 8 → Logisticien: Assigner un transitaire et expédier
//
// ACCÈS : Client, Commercial, Logisticien
// ============================================================

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PlateformeExport.Data;
using PlateformeExport.Models;

namespace PlateformeExport.Controllers;

// Les 3 rôles peuvent accéder à ce controller (chaque action filtre ensuite par rôle)
[Authorize(Roles = "Client,Commercial,Logisticien")]
public class CommandesController : Controller
{
    // Contexte Entity Framework = accès à la base de données
    private readonly AppDbContext _context;

    public CommandesController(AppDbContext context)
    {
        _context = context;
    }

    // ─── LISTE DES COMMANDES ─────────────────────────────────────────────────
    // Répond à : GET /Commandes/Index
    // Chaque rôle voit une liste différente + filtres de recherche et pagination
    public async Task<IActionResult> Index(string? search, string? statut, int page = 1)
    {
        const int pageSize = 10;

        // Récupérer le rôle et l'id de l'utilisateur connecté depuis le cookie
        var role   = User.FindFirstValue(ClaimTypes.Role);
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // Construire la requête de base avec les relations nécessaires
        var query = _context.Commandes
            .Include(c => c.Utilisateur)     // Pour afficher le nom du client
            .Include(c => c.CommandeLignes)  // Pour afficher le nombre de produits
            .AsQueryable();

        // ── Filtrage par rôle ─────────────────────────────────────────────────

        // Le Client ne voit QUE ses propres commandes
        if (role == "Client")
            query = query.Where(c => c.UtilisateurId == userId);

        // Le Logisticien ne voit que les commandes qui le concernent (étapes 4 à 8)
        if (role == "Logisticien")
            query = query.Where(c =>
                c.Statut == "Tarifs demandés"    ||  // Étape 4
                c.Statut == "Cotation reçue"     ||  // Étape 5
                c.Statut == "Offre envoyée"      ||  // Étape 6
                c.Statut == "Confirmée"          ||  // Étape 7
                c.Statut == "Documents préparés" ||  // Étape 8
                c.Statut == "Expédiée");             // Terminée

        // ── Filtres de recherche et statut ────────────────────────────────────

        // Filtre par statut (dropdown dans l'interface)
        if (!string.IsNullOrWhiteSpace(statut))
            query = query.Where(c => c.Statut == statut);

        // Filtre par texte (nom du client ou numéro de commande)
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(c =>
                c.Utilisateur!.Nom.Contains(search)    ||
                c.Utilisateur.Prenom.Contains(search)  ||
                c.CommandeId.ToString().Contains(search));

        // Données pour la vue (barre de recherche + pagination)
        ViewBag.Search     = search;
        ViewBag.Statut     = statut;
        ViewBag.Page       = page;
        ViewBag.TotalPages = (int)Math.Ceiling(await query.CountAsync() / (double)pageSize);

        // Exécuter la requête : plus récentes en premier + pagination
        return View(await query
            .OrderByDescending(c => c.DateCommande)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync());
    }

    // ─── DÉTAILS D'UNE COMMANDE ───────────────────────────────────────────────
    // Répond à : GET /Commandes/Details/5
    // Affiche les infos de la commande + le formulaire d'action selon l'étape actuelle
    public async Task<IActionResult> Details(int id)
    {
        // Charger la commande avec toutes ses relations (Utilisateur, Transitaire, Produits)
        var commande = await _context.Commandes
            .Include(c => c.Utilisateur)
            .Include(c => c.Transitaire)
            .Include(c => c.CommandeLignes)
                .ThenInclude(l => l.Produit) // Jointure imbriquée : lignes → produit
            .FirstOrDefaultAsync(c => c.CommandeId == id);

        if (commande == null) return NotFound();

        // Sécurité : un Client ne peut voir que SES propres commandes
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (User.IsInRole("Client") && commande.UtilisateurId != userId)
            return Forbid(); // Erreur 403 : accès interdit

        // Charger la cotation liée à cette commande (créée à l'étape 4)
        var cotation = await _context.Cotations
            .Include(co => co.Transitaire)
            .FirstOrDefaultAsync(co => co.CommandeId == id);
        ViewBag.Cotation = cotation;

        // Charger l'historique des changements de statut pour cette commande
        var historique = await _context.HistoriqueCommandes
            .Where(h => h.CommandeId == id)
            .OrderBy(h => h.DateModification) // Du plus ancien au plus récent
            .ToListAsync();
        ViewBag.Historique = historique;

        // Pour l'étape 8 : charger les transitaires avec leur disponibilité
        if (User.IsInRole("Logisticien") && commande.Statut == "Documents préparés")
        {
            // Trouver les transitaires déjà occupés sur d'autres commandes actives
            var busyIds = await _context.Commandes
                .Where(c => c.TransitaireId.HasValue
                         && c.Statut != "Expédiée"
                         && c.Statut != "Rejetée"
                         && c.CommandeId != id)
                .Select(c => c.TransitaireId!.Value)
                .ToListAsync();

            ViewBag.Transitaires      = await _context.Transitaires.ToListAsync();
            ViewBag.BusyTransitaireIds = busyIds;
        }

        return View(commande);
    }

    // ─── VUE D'IMPRESSION D'UNE COMMANDE ──────────────────────────────────────
    // Répond à : GET /Commandes/Print/5
    // Retourne une page HTML sans layout, optimisée pour l'impression
    public async Task<IActionResult> Print(int id)
    {
        var commande = await _context.Commandes
            .Include(c => c.Utilisateur)
            .Include(c => c.Transitaire)
            .Include(c => c.CommandeLignes)
                .ThenInclude(l => l.Produit)
            .FirstOrDefaultAsync(c => c.CommandeId == id);

        if (commande == null) return NotFound();

        // Vérification sécurité : un Client ne peut imprimer que ses commandes
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (User.IsInRole("Client") && commande.UtilisateurId != userId)
            return Forbid();

        // Charger l'historique pour l'inclure dans la fiche imprimée
        ViewBag.Historique = await _context.HistoriqueCommandes
            .Where(h => h.CommandeId == id)
            .OrderBy(h => h.DateModification)
            .ToListAsync();

        return View(commande);
    }

    // ═══════════════════════════════════════════════════════════════════════════
    // ÉTAPE 1 — CLIENT : CRÉER UNE COMMANDE
    // ═══════════════════════════════════════════════════════════════════════════

    // Afficher le formulaire de création (GET)
    [Authorize(Roles = "Client")]
    public async Task<IActionResult> Create()
    {
        await PopulateProduits(); // Charger la liste des produits pour le dropdown
        return View(new CommandeCreateViewModel { Lignes = new List<LigneVM> { new() } });
    }

    // Traiter la soumission du formulaire (POST)
    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Client")]
    public async Task<IActionResult> Create(CommandeCreateViewModel vm)
    {
        // Supprimer les lignes vides (produit non sélectionné)
        vm.Lignes.RemoveAll(l => l.ProduitId == 0);

        if (!vm.Lignes.Any())
            ModelState.AddModelError("", "Veuillez ajouter au moins un produit.");

        if (ModelState.IsValid)
        {
            // Créer la commande avec le statut initial "Demande reçue"
            var commande = new Commande
            {
                UtilisateurId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
                DateCommande  = DateTime.Now,
                Statut        = "Demande reçue" // Étape 1
            };

            // Ajouter les lignes de produits à la commande
            foreach (var l in vm.Lignes)
                commande.CommandeLignes.Add(new CommandeLigne
                {
                    ProduitId = l.ProduitId,
                    Quantite  = l.Quantite
                });

            _context.Commandes.Add(commande);
            await _context.SaveChangesAsync(); // INSERT dans Commandes + CommandeLignes

            // Enregistrer la création dans l'historique (AncienStatut = null car c'est la création)
            await LogHistorique(commande.CommandeId, null, "Demande reçue");
            await _context.SaveChangesAsync();

            TempData["Success"] = "Votre demande de cotation a été soumise avec succès.";
            return RedirectToAction(nameof(Index));
        }

        await PopulateProduits();
        return View(vm);
    }

    // ═══════════════════════════════════════════════════════════════════════════
    // ÉTAPE 2 — COMMERCIAL : VALIDER LE STOCK
    // Transition : "Demande reçue" → "Stock vérifié"
    // ═══════════════════════════════════════════════════════════════════════════

    [Authorize(Roles = "Commercial")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ValiderStock(int id, string? commentaire)
    {
        var c = await _context.Commandes.FindAsync(id);
        if (c == null) return NotFound();

        var ancienStatut = c.Statut;         // Sauvegarder l'ancien statut pour l'historique
        c.Statut                = "Stock vérifié";
        c.CommentaireCommercial = commentaire;

        await LogHistorique(id, ancienStatut, c.Statut); // Journaliser le changement
        await _context.SaveChangesAsync();               // UPDATE SQL

        return RedirectToAction(nameof(Details), new { id });
    }

    // ═══════════════════════════════════════════════════════════════════════════
    // ÉTAPE 3 — COMMERCIAL : DEMANDER LES TARIFS AU LOGISTICIEN
    // Transition : "Stock vérifié" → "Tarifs demandés"
    // ═══════════════════════════════════════════════════════════════════════════

    [Authorize(Roles = "Commercial")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DemanderTarifs(int id)
    {
        var c = await _context.Commandes.FindAsync(id);
        if (c == null) return NotFound();

        var ancienStatut = c.Statut;
        c.Statut = "Tarifs demandés";

        await LogHistorique(id, ancienStatut, c.Statut);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Demande de tarifs envoyée au logisticien.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // ═══════════════════════════════════════════════════════════════════════════
    // ÉTAPE 4 — LOGISTICIEN : SOUMETTRE LA COTATION TRANSPORT
    // Transition : "Tarifs demandés" → "Cotation reçue"
    // Crée aussi un enregistrement dans la table Cotations
    // ═══════════════════════════════════════════════════════════════════════════

    [Authorize(Roles = "Logisticien")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SoumettreCotation(int id, decimal prixTransport, string? commentaireTransport)
    {
        var c = await _context.Commandes.FindAsync(id);
        if (c == null) return NotFound();

        var ancienStatut         = c.Statut;
        c.PrixTransport          = prixTransport;
        c.CommentaireTransport   = commentaireTransport;
        c.Statut                 = "Cotation reçue";

        // Créer un enregistrement dans la table Cotations (traçabilité)
        var cotation = new Cotation
        {
            CommandeId  = id,
            Prix        = prixTransport,
            Commentaire = commentaireTransport,
            DateCotation = DateTime.Now
        };
        _context.Cotations.Add(cotation);

        await LogHistorique(id, ancienStatut, c.Statut);
        await _context.SaveChangesAsync(); // INSERT Cotation + UPDATE Commande

        TempData["Success"] = "Cotation transport soumise au commercial.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // ═══════════════════════════════════════════════════════════════════════════
    // ÉTAPE 5 — COMMERCIAL : ENVOYER L'OFFRE AU CLIENT
    // Transition : "Cotation reçue" → "Offre envoyée"
    // ═══════════════════════════════════════════════════════════════════════════

    [Authorize(Roles = "Commercial")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EnvoyerOffre(int id, decimal prixOffert, string? commentaireOffre)
    {
        var c = await _context.Commandes.FindAsync(id);
        if (c == null) return NotFound();

        var ancienStatut   = c.Statut;
        c.PrixOffert       = prixOffert;
        c.CommentaireOffre = commentaireOffre;
        c.Statut           = "Offre envoyée";

        await LogHistorique(id, ancienStatut, c.Statut);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Offre envoyée au client.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // ═══════════════════════════════════════════════════════════════════════════
    // ÉTAPE 6a — CLIENT : CONFIRMER LA COMMANDE
    // Transition : "Offre envoyée" → "Confirmée"
    // ═══════════════════════════════════════════════════════════════════════════

    [Authorize(Roles = "Client")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmerCommande(int id)
    {
        var c = await _context.Commandes.FindAsync(id);
        if (c == null) return NotFound();

        // Vérification de sécurité : seul le client propriétaire peut confirmer
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (c.UtilisateurId != userId) return Forbid();

        var ancienStatut = c.Statut;
        c.Statut = "Confirmée";

        await LogHistorique(id, ancienStatut, c.Statut);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Commande confirmée. Merci !";
        return RedirectToAction(nameof(Details), new { id });
    }

    // ═══════════════════════════════════════════════════════════════════════════
    // ÉTAPE 6b — CLIENT : REJETER LA COMMANDE
    // Transition : "Offre envoyée" → "Rejetée" (fin du processus)
    // ═══════════════════════════════════════════════════════════════════════════

    [Authorize(Roles = "Client")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RejeterCommande(int id)
    {
        var c = await _context.Commandes.FindAsync(id);
        if (c == null) return NotFound();

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (c.UtilisateurId != userId) return Forbid();

        var ancienStatut = c.Statut;
        c.Statut = "Rejetée";

        await LogHistorique(id, ancienStatut, c.Statut);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id });
    }

    // ═══════════════════════════════════════════════════════════════════════════
    // ÉTAPE 7 — COMMERCIAL : PRÉPARER LES DOCUMENTS D'EXPORT
    // Transition : "Confirmée" → "Documents préparés"
    // ═══════════════════════════════════════════════════════════════════════════

    [Authorize(Roles = "Commercial")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> PreparerDocuments(int id)
    {
        var c = await _context.Commandes.FindAsync(id);
        if (c == null) return NotFound();

        var ancienStatut = c.Statut;
        c.Statut = "Documents préparés";

        await LogHistorique(id, ancienStatut, c.Statut);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Documents marqués comme préparés. Le logisticien peut procéder à l'expédition.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // ═══════════════════════════════════════════════════════════════════════════
    // ÉTAPE 8 — LOGISTICIEN : ASSIGNER UN TRANSITAIRE ET EXPÉDIER
    // Transition : "Documents préparés" → "Expédiée" (fin du processus)
    // ═══════════════════════════════════════════════════════════════════════════

    [Authorize(Roles = "Logisticien")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarquerExpedition(int id, int transitaireId)
    {
        var c = await _context.Commandes.FindAsync(id);
        if (c == null) return NotFound();

        // Vérifier que le transitaire sélectionné n'est pas déjà occupé
        // (un transitaire ne peut gérer qu'une seule commande active à la fois)
        var transitaireDejaOccupe = await _context.Commandes.AnyAsync(x =>
            x.TransitaireId == transitaireId &&
            x.Statut != "Expédiée" &&  // Pas sur une commande terminée
            x.Statut != "Rejetée"  &&  // Pas sur une commande rejetée
            x.CommandeId != id);       // Pas sur la commande actuelle

        if (transitaireDejaOccupe)
        {
            TempData["Error"] = "Ce transitaire est déjà affecté à une commande en cours. Veuillez en choisir un autre.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var ancienStatut  = c.Statut;
        c.TransitaireId   = transitaireId;
        c.Statut          = "Expédiée";

        // Mettre à jour la cotation avec le transitaire finalement choisi
        var cotation = await _context.Cotations.FirstOrDefaultAsync(co => co.CommandeId == id);
        if (cotation != null)
            cotation.TransitaireId = transitaireId;

        await LogHistorique(id, ancienStatut, c.Statut);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Commande marquée comme expédiée et transitaire assigné.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // ═══════════════════════════════════════════════════════════════════════════
    // MÉTHODES PRIVÉES (helpers réutilisables)
    // ═══════════════════════════════════════════════════════════════════════════

    // Charge la liste des produits dans ViewBag pour les dropdowns du formulaire
    private async Task PopulateProduits()
    {
        ViewBag.Produits = await _context.Produits
            .Select(p => new SelectListItem
            {
                Value = p.ProduitId.ToString(),
                Text  = $"{p.Designation} ({p.Reference})"
            }).ToListAsync();
    }

    // Enregistre un changement de statut dans la table HistoriqueCommandes
    // ancienStatut = null uniquement lors de la création de la commande
    private async Task LogHistorique(int commandeId, string? ancienStatut, string nouveauStatut)
    {
        _context.HistoriqueCommandes.Add(new HistoriqueCommande
        {
            CommandeId       = commandeId,
            AncienStatut     = ancienStatut,
            NouveauStatut    = nouveauStatut,
            ModifiePar       = User.Identity!.Name ?? "Système", // Nom de l'utilisateur connecté
            DateModification = DateTime.Now
        });
        await Task.CompletedTask;
    }
}
