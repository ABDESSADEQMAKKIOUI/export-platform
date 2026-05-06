# TransitairesController — Gestion des Transitaires

**Fichier :** `Controllers/TransitairesController.cs`
**Vues :** `Views/Transitaires/Index.cshtml`, `Create.cshtml`, `Edit.cshtml`, `Details.cshtml`, `Delete.cshtml`
**Accès :** Admin et Logisticien

---

## Rôle du controller

Un transitaire est une entreprise de transport international (ex: DHL, Maersk).
Ce controller gère leur liste CRUD avec recherche et pagination.
Le Logisticien consulte cette liste pour choisir un transitaire lors de l'expédition.

---

## Méthode 1 — `Index()` — Liste + Recherche + Pagination

```csharp
public async Task<IActionResult> Index(string? search, int page = 1)
```

**Ce que fait le code :**
Filtre sur `Nom`, `Pays` ou `Contact` du transitaire.

**Ce qu'on montre à l'écran :**
- Se connecter en Logisticien → cliquer "Transitaires" dans la navbar
- Montrer les 3 transitaires de démo (Maroc Express, Euro Freight, Global Transit)
- Rechercher "Maroc" → filtrer par pays
- Montrer la disponibilité (certains peuvent être marqués "Occupé" dans les commandes)

---

## Méthode 2 — `Create()` — Ajouter un transitaire

```csharp
public async Task<IActionResult> Create(Transitaire model)
```

**Ce que fait le code :**
Formulaire avec Nom, Pays, Contact → INSERT SQL.

**Ce qu'on montre à l'écran :**
- Cliquer "Nouveau transitaire"
- Remplir : Nom = "Atlas Logistique", Pays = "Maroc", Contact = "contact@atlas.ma"
- Sauvegarder → apparaît dans la liste disponible pour les expéditions

---

## Méthode 3 — `Edit()` et `Delete()`

Mêmes principes que les autres controllers CRUD.

**Ce qu'on montre à l'écran :**
- Modifier le contact d'un transitaire → UPDATE SQL
- Supprimer un transitaire → DELETE SQL (page de confirmation)

---

## Points clés à mentionner

| Concept | Explication |
|---|---|
| Deux rôles | Admin gère, Logisticien consulte et utilise |
| Lien avec Commandes | Un transitaire est assigné à une commande à l'étape 8 |
| Contrainte d'occupation | Un transitaire ne peut pas être sur 2 commandes actives en même temps |
