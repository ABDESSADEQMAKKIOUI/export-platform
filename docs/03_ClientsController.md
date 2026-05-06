# ClientsController — Gestion des Clients

**Fichier :** `Controllers/ClientsController.cs`
**Vues :** `Views/Clients/Index.cshtml`, `Create.cshtml`, `Edit.cshtml`, `Details.cshtml`, `Delete.cshtml`
**Accès :** Admin et Commercial

---

## Rôle du controller

Gestion complète CRUD des clients de la plateforme, avec recherche par
nom/email/pays et pagination (8 clients par page).

---

## Méthode 1 — `Index()` — Liste + Recherche + Pagination

```csharp
public async Task<IActionResult> Index(string? search, int page = 1)
```

**Ce que fait le code :**
1. Construit une requête LINQ sur la table `Clients`
2. Si `search` n'est pas vide → filtre avec `.Where(... Contains(search))`
3. Calcule le nombre total de pages : `Math.Ceiling(total / pageSize)`
4. Applique la pagination : `.Skip((page-1) * 8).Take(8)`
5. Exécute la requête avec `.ToListAsync()`

**Ce qu'on montre à l'écran :**
- Se connecter en Commercial → navbar → "Clients"
- Montrer la liste complète
- Taper un nom dans la barre de recherche → cliquer rechercher
- Montrer que l'URL change avec `?search=...`
- Si plus de 8 clients : montrer les boutons de pagination

---

## Méthode 2 — `Create()` GET + POST — Ajouter un client

```csharp
public IActionResult Create() => View();

[HttpPost, ValidateAntiForgeryToken]
public async Task<IActionResult> Create(Client model)
```

**Ce que fait le code :**
- GET : affiche le formulaire vide
- POST : vérifie la validité (`ModelState.IsValid`) → `_context.Clients.Add(model)` → `SaveChangesAsync()` → INSERT SQL

**Ce qu'on montre à l'écran :**
- Cliquer "Nouveau client"
- Remplir le formulaire (Nom, Email, Pays, Téléphone)
- Cliquer Enregistrer → observer le retour à la liste avec le nouveau client

---

## Méthode 3 — `Edit()` GET + POST — Modifier un client

```csharp
public async Task<IActionResult> Edit(int id)

[HttpPost, ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(int id, Client model)
```

**Ce que fait le code :**
- GET : charge le client par id (`FindAsync`) → affiche le formulaire pré-rempli
- POST : `_context.Update(model)` → `SaveChangesAsync()` → UPDATE SQL

**Ce qu'on montre à l'écran :**
- Cliquer le bouton crayon sur un client
- Modifier le numéro de téléphone
- Sauvegarder → observer la mise à jour dans la liste

---

## Méthode 4 — `Delete()` — Supprimer un client

```csharp
public async Task<IActionResult> Delete(int id)
public async Task<IActionResult> DeleteConfirmed(int id)
```

**Ce que fait le code :**
- GET : affiche une page de confirmation avec les infos du client
- POST : `_context.Clients.Remove(client)` → `SaveChangesAsync()` → DELETE SQL

**Ce qu'on montre à l'écran :**
- Cliquer la corbeille sur un client
- Montrer la page de confirmation
- Confirmer → le client disparaît de la liste

---

## Points clés à mentionner

| Concept | Explication |
|---|---|
| `AsQueryable()` | Permet de construire la requête dynamiquement avant de l'exécuter |
| `Contains(search)` | Génère un `LIKE '%search%'` en SQL |
| `Skip / Take` | Pagination : sauter les pages précédentes, prendre N éléments |
| `FindAsync(id)` | SELECT par clé primaire — le plus rapide |
| `ModelState.IsValid` | Vérifie les annotations de validation du modèle |
| `[ValidateAntiForgeryToken]` | Protection contre les attaques CSRF |
