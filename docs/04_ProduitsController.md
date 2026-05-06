# ProduitsController — Catalogue de Produits

**Fichier :** `Controllers/ProduitsController.cs`
**Vues :** `Views/Produits/Index.cshtml`, `Create.cshtml`, `Edit.cshtml`, `Details.cshtml`, `Delete.cshtml`
**Accès :** Admin uniquement

---

## Rôle du controller

Gestion CRUD du catalogue de produits exportables, avec recherche
par désignation ou référence et pagination (8 produits par page).

---

## Méthode 1 — `Index()` — Liste + Recherche + Pagination

```csharp
public async Task<IActionResult> Index(string? search, int page = 1)
```

**Ce que fait le code :**
1. Requête LINQ sur `Produits`
2. Filtre optionnel sur `Designation` ou `Reference`
3. Tri alphabétique par désignation
4. Pagination 8 éléments/page

**Ce qu'on montre à l'écran :**
- Se connecter en Admin → cliquer "Produits" dans le dashboard
- Montrer la liste des produits (référence, désignation, poids, unité)
- Rechercher "acier" ou une référence → montrer les résultats filtrés

---

## Méthode 2 — `Create()` — Ajouter un produit

```csharp
public IActionResult Create() => View();
public async Task<IActionResult> Create(Produit model)
```

**Ce que fait le code :**
- Formulaire avec : Référence, Désignation, Poids (decimal), Unité
- Validation des champs requis via `ModelState.IsValid`
- INSERT SQL via `_context.Produits.Add(model)`

**Ce qu'on montre à l'écran :**
- Cliquer "Nouveau produit"
- Remplir : Référence = "PROD-001", Désignation = "Acier inoxydable", Poids = 12.5, Unité = "kg"
- Sauvegarder → apparaît dans la liste

---

## Méthode 3 — `Edit()` — Modifier un produit

```csharp
public async Task<IActionResult> Edit(int id, Produit model)
```

**Ce que fait le code :**
Charge le produit, pré-remplit le formulaire, puis UPDATE SQL.

**Ce qu'on montre à l'écran :**
- Modifier le poids d'un produit → sauvegarder → liste mise à jour

---

## Méthode 4 — `Delete()` — Supprimer un produit

**Ce qu'on montre à l'écran :**
- Page de confirmation avant suppression → DELETE SQL

---

## Points clés à mentionner

| Concept | Explication |
|---|---|
| `[Authorize(Roles = "Admin")]` | Restreint l'accès à ce controller au seul Admin |
| `decimal` pour le poids | Précision des nombres décimaux en C# |
| Séparation des rôles | Un Commercial ne voit pas les produits (il les utilise dans les commandes) |
