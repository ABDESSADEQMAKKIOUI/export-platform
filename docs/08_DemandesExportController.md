# DemandesExportController — Gestion des Demandes d'Export

**Fichier :** `Controllers/DemandesExportController.cs`
**Vues :** `Views/DemandesExport/Index.cshtml`, `Create.cshtml`, `Edit.cshtml`, `Details.cshtml`, `Delete.cshtml`
**Accès :** Commercial (créer/modifier), Logisticien (consulter + simuler cotation)

---

## Rôle du controller

Gère les demandes d'export envoyées par les clients commerciaux.
Une demande d'export lie un **client**, un **produit** et une **quantité**.
Le logisticien peut y associer une cotation de prix simulée.

---

## Méthode 1 — `Index()` — Liste filtrée par rôle

```csharp
public async Task<IActionResult> Index()
```

**Ce que fait le code :**
- Charge les demandes avec : Client, Produit, Utilisateur (via `Include`)
- **Commercial** → voit uniquement ses propres demandes (`UtilisateurId == userId`)
- **Logisticien** → voit toutes les demandes

**Ce qu'on montre à l'écran :**
- Se connecter en Commercial → "Demandes Export"
- Montrer la liste : client, produit, quantité, date, statut (Créée / Cotation obtenue)
- Se connecter en Logisticien → montrer qu'il voit toutes les demandes

---

## Méthode 2 — `Create()` — Créer une demande (Commercial seulement)

```csharp
[Authorize(Roles = "Commercial")]
public async Task<IActionResult> Create(DemandesExport model)
```

**Ce que fait le code :**
1. Charge les dropdowns Clients et Produits (`SelectList`)
2. Associe automatiquement l'utilisateur connecté (`UtilisateurId`)
3. Date de création = maintenant (`DateDemande = DateTime.Now`)
4. Statut initial = "Créée"
5. `ModelState.Remove("Utilisateur")` → ignore la validation de navigation

**Ce qu'on montre à l'écran :**
- Commercial → "Nouvelle Demande"
- Sélectionner un client dans le dropdown, un produit, saisir une quantité
- Sauvegarder → statut "Créée" dans la liste

---

## Méthode 3 — `Edit()` — Modifier une demande

```csharp
[Authorize(Roles = "Commercial")]
public async Task<IActionResult> Edit(int id, DemandesExport model)
```

**Ce que fait le code :**
Charge la demande existante, met à jour Client, Produit, Quantité uniquement (pas la date ni le statut).

**Ce qu'on montre à l'écran :**
- Cliquer crayon → modifier la quantité → sauvegarder

---

## Méthode 4 — `Details()` — Détails avec cotations liées

```csharp
public async Task<IActionResult> Details(int id)
```

**Ce que fait le code :**
Charge la demande avec ses cotations et le transitaire de chaque cotation.
```csharp
.Include(d => d.Cotations).ThenInclude(c => c.Transitaire)
```

**Ce qu'on montre à l'écran :**
- Cliquer "Voir" sur une demande avec cotation obtenue
- Montrer le tableau des cotations : prix, date, transitaire, commentaire

---

## Méthode 5 — `ObtenirCotation()` — Logisticien simule une cotation

```csharp
[Authorize(Roles = "Logisticien"), HttpPost]
public async Task<IActionResult> ObtenirCotation(int id)
```

**Ce que fait le code :**
1. Prend le premier transitaire disponible
2. Génère un prix aléatoire entre 500€ et 5000€ (`Random.NextDouble() * 4500 + 500`)
3. Crée un enregistrement `Cotation` lié à la demande
4. Met à jour le statut de la demande → "Cotation obtenue"

**Ce qu'on montre à l'écran :**
- Logisticien → détails d'une demande au statut "Créée"
- Cliquer "Obtenir une cotation"
- Montrer le statut qui passe à "Cotation obtenue" avec le prix simulé affiché

---

## Points clés à mentionner

| Concept | Explication |
|---|---|
| `SelectList` | Crée un dropdown HTML depuis une liste C# |
| `ModelState.Remove()` | Ignore la validation des propriétés de navigation |
| `ThenInclude` | Jointure imbriquée : Cotations → Transitaire |
| Prix simulé | `Random` pour la démo — en prod ce serait une API transport |
