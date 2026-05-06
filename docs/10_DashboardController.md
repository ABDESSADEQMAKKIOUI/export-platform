# DashboardController — Tableaux de Bord

**Fichier :** `Controllers/DashboardController.cs`
**Vues :** `Views/Dashboard/Commercial.cshtml`, `Views/Dashboard/Logisticien.cshtml`
**Accès :** Commercial → action `Commercial()` | Logisticien → action `Logisticien()`

---

## Rôle du controller

Affiche des tableaux de bord avec des statistiques en temps réel.
C'est la première page vue par le Commercial et le Logisticien après connexion.

---

## Méthode 1 — `Commercial()` — Dashboard du Commercial

```csharp
[Authorize(Roles = "Commercial")]
public async Task<IActionResult> Commercial()
```

**Ce que fait le code :**
1. Charge **toutes** les commandes en mémoire (une seule requête SQL)
2. Calcule les statistiques avec LINQ en mémoire (pas de requêtes supplémentaires)

```csharp
ViewBag.TotalCommandes    = commandes.Count;
ViewBag.AValiderStock     = commandes.Count(c => c.Statut == "Demande reçue");
ViewBag.AEnvoyerOffre     = commandes.Count(c => c.Statut == "Cotation reçue");
ViewBag.Expediees         = commandes.Count(c => c.Statut == "Expédiée");
ViewBag.ChiffreAffaires   = commandes.Where(...).Sum(c => c.PrixOffert ?? 0);
```

3. Filtre les **commandes urgentes** (étapes 1 et 5) → max 8 affichées

**Ce qu'on montre à l'écran :**
- Se connecter en Commercial → arriver directement sur ce dashboard
- Montrer les 4 cartes de statistiques (total, à valider, offres à envoyer, expédiées)
- Montrer le chiffre d'affaires calculé
- Montrer la liste des commandes urgentes avec lien direct vers chacune
- Cliquer "Traiter" → aller directement à la commande concernée

---

## Méthode 2 — `Logisticien()` — Dashboard du Logisticien

```csharp
[Authorize(Roles = "Logisticien")]
public async Task<IActionResult> Logisticien()
```

**Ce que fait le code :**
1. Charge les commandes avec leurs transitaires
2. Calcule :
   - Cotations à fournir (statut "Tarifs demandés")
   - Expéditions à effectuer (statut "Documents préparés")
   - Transitaires actuellement occupés (`.Select(TransitaireId).Distinct().Count()`)

**Ce qu'on montre à l'écran :**
- Se connecter en Logisticien → arriver sur ce dashboard
- Montrer les cartes : cotations urgentes, expéditions à faire, déjà expédiées
- Montrer le nombre de transitaires occupés vs disponibles
- Cliquer "Fournir cotation" → aller directement à la commande concernée

---

## Points clés à mentionner

| Concept | Explication |
|---|---|
| Une seule requête SQL | Toute la liste chargée une fois, stats calculées en C# (LINQ) |
| `Count(c => c.Statut == "...")` | Compte les éléments correspondant à un critère |
| `Sum(c => c.PrixOffert ?? 0)` | Additionne les prix en gérant les valeurs null |
| `.Distinct()` | Élimine les doublons avant de compter |
| `Take(8)` | Limite l'affichage aux 8 commandes les plus urgentes |
