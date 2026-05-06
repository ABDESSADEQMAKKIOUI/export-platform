# AdminController — Tableau de bord Admin

**Fichier :** `Controllers/AdminController.cs`
**Vue :** `Views/Admin/Index.cshtml`
**Accès :** Admin uniquement

---

## Rôle du controller

Affiche le tableau de bord de l'administrateur avec des statistiques globales
sur toutes les entités de la plateforme.

---

## Méthode — `Index()` GET

```csharp
public async Task<IActionResult> Index()
```

**Ce que fait le code :**
Exécute 6 requêtes COUNT en base de données via Entity Framework
et passe les résultats à la vue via `ViewBag`.

```csharp
ViewBag.NbUtilisateurs = await _context.Utilisateurs.CountAsync();
ViewBag.NbClients      = await _context.Clients.CountAsync();
ViewBag.NbProduits     = await _context.Produits.CountAsync();
ViewBag.NbTransitaires = await _context.Transitaires.CountAsync();
ViewBag.NbDemandes     = await _context.DemandesExports.CountAsync();
ViewBag.NbCotations    = await _context.Cotations.CountAsync();
```

**Ce qu'on montre à l'écran :**
- Se connecter avec `admin@plateforme.com` / `Admin123`
- Montrer le tableau de bord avec les 6 cartes de statistiques
- Cliquer sur chaque bouton "Gérer" pour naviguer vers les sections
- Montrer que seul l'Admin voit ce menu (tester avec un autre rôle → accès refusé)

---

## Points clés à mentionner

| Concept | Explication |
|---|---|
| `[Authorize(Roles = "Admin")]` | Seul le rôle Admin peut accéder à ce controller |
| `CountAsync()` | Exécute un `SELECT COUNT(*)` SQL asynchrone |
| `ViewBag` | Dictionnaire dynamique pour passer des données simples à la vue |
| `async/await` | Évite de bloquer le serveur pendant l'attente de la base de données |
