// ============================================================
// CONTROLLER : ProfilController
// RÔLE : Permet à l'utilisateur connecté de voir et modifier
//        son propre profil (nom, email, mot de passe).
// ACCÈS : Tous les rôles connectés (Admin, Commercial, Logisticien, Client)
// ============================================================

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlateformeExport.Data;
using PlateformeExport.Helpers;

namespace PlateformeExport.Controllers;

// [Authorize] = seuls les utilisateurs connectés peuvent accéder à ce controller
[Authorize]
public class ProfilController : Controller
{
    // _context est notre "pont" vers la base de données (Entity Framework)
    private readonly AppDbContext _context;

    // Le constructeur reçoit le contexte EF par injection de dépendances
    public ProfilController(AppDbContext context)
    {
        _context = context;
    }

    // ─── AFFICHER LE PROFIL (GET) ─────────────────────────────────────────────
    // Cette action répond à : GET /Profil/Index
    public async Task<IActionResult> Index()
    {
        // Récupérer l'ID de l'utilisateur connecté depuis le cookie d'authentification
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // Chercher l'utilisateur en base de données avec son rôle (Include = jointure SQL)
        var user = await _context.Utilisateurs
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.UtilisateurId == userId);

        // Si l'utilisateur n'existe pas → erreur 404
        if (user == null) return NotFound();

        // Envoyer l'utilisateur à la vue pour affichage
        return View(user);
    }

    // ─── MODIFIER LE PROFIL (POST) ────────────────────────────────────────────
    // Cette action répond à : POST /Profil/Index (soumission du formulaire)
    [HttpPost]
    [ValidateAntiForgeryToken] // Protection contre les attaques CSRF
    public async Task<IActionResult> Index(string nom, string prenom, string email,
                                           string? motDePasseActuel, string? nouveauMotDePasse)
    {
        // Récupérer l'ID de l'utilisateur connecté
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // Charger l'utilisateur depuis la base de données
        var user = await _context.Utilisateurs
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.UtilisateurId == userId);

        if (user == null) return NotFound();

        // Vérification : les champs obligatoires ne doivent pas être vides
        if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(prenom) || string.IsNullOrWhiteSpace(email))
        {
            TempData["Error"] = "Nom, prénom et email sont obligatoires.";
            return View(user);
        }

        // Vérification : l'email ne doit pas déjà être utilisé par un AUTRE compte
        var emailDejaUtilise = await _context.Utilisateurs
            .AnyAsync(u => u.Email == email && u.UtilisateurId != userId);

        if (emailDejaUtilise)
        {
            TempData["Error"] = "Cet email est déjà utilisé par un autre compte.";
            return View(user);
        }

        // Si l'utilisateur veut changer son mot de passe
        if (!string.IsNullOrWhiteSpace(nouveauMotDePasse))
        {
            // Vérifier que le mot de passe actuel saisi est correct (on compare les hash SHA256)
            if (string.IsNullOrWhiteSpace(motDePasseActuel) || PasswordHelper.Hash(motDePasseActuel) != user.MotDePasse)
            {
                TempData["Error"] = "Le mot de passe actuel est incorrect.";
                return View(user);
            }

            // Hasher et enregistrer le nouveau mot de passe
            user.MotDePasse = PasswordHelper.Hash(nouveauMotDePasse);
        }

        // Mettre à jour les informations de l'utilisateur
        user.Nom    = nom;
        user.Prenom = prenom;
        user.Email  = email;

        // Sauvegarder les modifications dans la base de données
        await _context.SaveChangesAsync();

        // Rafraîchir le cookie d'authentification avec le nouveau nom affiché
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.UtilisateurId.ToString()),
            new Claim(ClaimTypes.Name,           $"{user.Prenom} {user.Nom}"),
            new Claim(ClaimTypes.Email,          user.Email),
            new Claim(ClaimTypes.Role,           user.Role.Nom)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        // Message de succès affiché à l'utilisateur
        TempData["Success"] = "Profil mis à jour avec succès.";
        return RedirectToAction(nameof(Index));
    }
}
