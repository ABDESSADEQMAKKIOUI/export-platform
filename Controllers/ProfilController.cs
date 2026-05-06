using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlateformeExport.Data;
using PlateformeExport.Helpers;

namespace PlateformeExport.Controllers;

[Authorize]
public class ProfilController : Controller
{
    private readonly AppDbContext _context;

    public ProfilController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await _context.Utilisateurs
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.UtilisateurId == userId);
        if (user == null) return NotFound();
        return View(user);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(string nom, string prenom, string email,
                                           string? motDePasseActuel, string? nouveauMotDePasse)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await _context.Utilisateurs
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.UtilisateurId == userId);
        if (user == null) return NotFound();

        if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(prenom) || string.IsNullOrWhiteSpace(email))
        {
            TempData["Error"] = "Nom, prénom et email sont obligatoires.";
            return View(user);
        }

        var emailDejaUtilise = await _context.Utilisateurs
            .AnyAsync(u => u.Email == email && u.UtilisateurId != userId);
        if (emailDejaUtilise)
        {
            TempData["Error"] = "Cet email est déjà utilisé par un autre compte.";
            return View(user);
        }

        if (!string.IsNullOrWhiteSpace(nouveauMotDePasse))
        {
            if (string.IsNullOrWhiteSpace(motDePasseActuel) || PasswordHelper.Hash(motDePasseActuel) != user.MotDePasse)
            {
                TempData["Error"] = "Le mot de passe actuel est incorrect.";
                return View(user);
            }
            user.MotDePasse = PasswordHelper.Hash(nouveauMotDePasse);
        }

        user.Nom    = nom;
        user.Prenom = prenom;
        user.Email  = email;
        await _context.SaveChangesAsync();

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.UtilisateurId.ToString()),
            new Claim(ClaimTypes.Name,           $"{user.Prenom} {user.Nom}"),
            new Claim(ClaimTypes.Email,          user.Email),
            new Claim(ClaimTypes.Role,           user.Role.Nom)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        TempData["Success"] = "Profil mis à jour avec succès.";
        return RedirectToAction(nameof(Index));
    }
}
