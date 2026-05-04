using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlateformeExport.Data;

namespace PlateformeExport.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly AppDbContext _context;

    public AdminController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.NbUtilisateurs = await _context.Utilisateurs.CountAsync();
        ViewBag.NbClients = await _context.Clients.CountAsync();
        ViewBag.NbProduits = await _context.Produits.CountAsync();
        ViewBag.NbTransitaires = await _context.Transitaires.CountAsync();
        ViewBag.NbDemandes = await _context.DemandesExports.CountAsync();
        ViewBag.NbCotations = await _context.Cotations.CountAsync();
        return View();
    }
}
