// ============================================================
// CONTROLLER : DashboardController
// RÔLE : Affiche les tableaux de bord statistiques pour
//        le Commercial et le Logisticien.
// ACCÈS : Commercial → action Commercial()
//         Logisticien → action Logisticien()
// ============================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlateformeExport.Data;

namespace PlateformeExport.Controllers;

// Seuls le Commercial et le Logisticien peuvent accéder à ce controller
[Authorize(Roles = "Commercial,Logisticien")]
public class DashboardController : Controller
{
    // Contexte Entity Framework pour accéder à la base de données
    private readonly AppDbContext _context;

    public DashboardController(AppDbContext context)
    {
        _context = context;
    }

    // ─── TABLEAU DE BORD COMMERCIAL ───────────────────────────────────────────
    // Répond à : GET /Dashboard/Commercial
    // Accessible uniquement par le rôle Commercial
    [Authorize(Roles = "Commercial")]
    public async Task<IActionResult> Commercial()
    {
        // Charger toutes les commandes avec les informations liées (utilisateur + lignes)
        var commandes = await _context.Commandes
            .Include(c => c.Utilisateur)     // Jointure avec la table Utilisateurs
            .Include(c => c.CommandeLignes)  // Jointure avec la table CommandeLignes
            .OrderByDescending(c => c.DateCommande)
            .ToListAsync();

        // ── Statistiques calculées avec LINQ ──────────────────────────────────

        // Nombre total de commandes
        ViewBag.TotalCommandes = commandes.Count;

        // Commandes en attente de validation du stock (étape 2)
        ViewBag.AValiderStock = commandes.Count(c => c.Statut == "Demande reçue");

        // Commandes en attente de cotation du logisticien (étape 4)
        ViewBag.EnAttenteCotation = commandes.Count(c => c.Statut == "Tarifs demandés");

        // Commandes avec une cotation reçue → offre à envoyer au client (étape 5)
        ViewBag.AEnvoyerOffre = commandes.Count(c => c.Statut == "Cotation reçue");

        // Commandes confirmées → documents à préparer (étape 7)
        ViewBag.APreparerDocs = commandes.Count(c => c.Statut == "Confirmée");

        // Commandes totalement expédiées
        ViewBag.Expediees = commandes.Count(c => c.Statut == "Expédiée");

        // Commandes rejetées par le client
        ViewBag.Rejetees = commandes.Count(c => c.Statut == "Rejetée");

        // Chiffre d'affaires = somme des prix offerts sur les commandes non rejetées
        ViewBag.ChiffreAffaires = commandes
            .Where(c => c.PrixOffert.HasValue && c.Statut != "Rejetée")
            .Sum(c => c.PrixOffert ?? 0);

        // Nombre total de demandes d'export dans la base
        ViewBag.NbDemandes = await _context.DemandesExports.CountAsync();

        // ── Commandes urgentes (nécessitent une action immédiate du Commercial) ──
        // On filtre uniquement les commandes aux étapes 1 et 5 (où le Commercial doit agir)
        var commandesUrgentes = commandes
            .Where(c => c.Statut == "Demande reçue" || c.Statut == "Cotation reçue")
            .Take(8) // Limiter à 8 pour ne pas surcharger l'affichage
            .ToList();

        // Envoyer la liste à la vue
        return View(commandesUrgentes);
    }

    // ─── TABLEAU DE BORD LOGISTICIEN ──────────────────────────────────────────
    // Répond à : GET /Dashboard/Logisticien
    // Accessible uniquement par le rôle Logisticien
    [Authorize(Roles = "Logisticien")]
    public async Task<IActionResult> Logisticien()
    {
        // Charger les commandes avec toutes les informations nécessaires
        var commandes = await _context.Commandes
            .Include(c => c.Utilisateur)
            .Include(c => c.CommandeLignes)
            .Include(c => c.Transitaire) // Jointure avec la table Transitaires
            .OrderByDescending(c => c.DateCommande)
            .ToListAsync();

        // ── Statistiques calculées avec LINQ ──────────────────────────────────

        // Commandes qui attendent une cotation transport (étape 4)
        ViewBag.ACotation = commandes.Count(c => c.Statut == "Tarifs demandés");

        // Commandes prêtes à être expédiées (étape 8)
        ViewBag.AExpedier = commandes.Count(c => c.Statut == "Documents préparés");

        // Commandes déjà expédiées
        ViewBag.Expediees = commandes.Count(c => c.Statut == "Expédiée");

        // Nombre total de cotations enregistrées
        ViewBag.NbCotations = await _context.Cotations.CountAsync();

        // Nombre total de transitaires enregistrés
        ViewBag.NbTransitaires = await _context.Transitaires.CountAsync();

        // Transitaires actuellement occupés sur une commande active
        ViewBag.TransitairesOccupes = commandes
            .Where(c => c.TransitaireId.HasValue && c.Statut != "Expédiée" && c.Statut != "Rejetée")
            .Select(c => c.TransitaireId!.Value)
            .Distinct() // Sans doublons
            .Count();

        // ── Commandes urgentes (nécessitent une action immédiate du Logisticien) ──
        var commandesUrgentes = commandes
            .Where(c => c.Statut == "Tarifs demandés" || c.Statut == "Documents préparés")
            .Take(8)
            .ToList();

        return View(commandesUrgentes);
    }
}
