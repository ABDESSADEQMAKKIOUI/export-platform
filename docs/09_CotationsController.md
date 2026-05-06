# CotationsController — Gestion des Cotations

**Fichier :** `Controllers/CotationsController.cs`
**Vues :** `Views/Cotations/Index.cshtml`, `Create.cshtml`, `Edit.cshtml`, `Details.cshtml`, `Delete.cshtml`
**Accès :** Logisticien uniquement

---

## Rôle du controller

Gère les cotations de transport manuelles. Une cotation peut être liée
soit à une **demande d'export**, soit à une **commande** du workflow.

---

## Méthode 1 — `Index()` — Liste de toutes les cotations

```csharp
public async Task<IActionResult> Index()
```

**Ce que fait le code :**
Charge toutes les cotations avec Client (via Demande) et Transitaire, triées par date décroissante.

**Ce qu'on montre à l'écran :**
- Logisticien → "Cotations" dans la navbar
- Montrer le tableau : Client, Transitaire, Prix, Date, Commentaire

---

## Méthode 2 — `Details()` — Détails d'une cotation avec commande liée

```csharp
public async Task<IActionResult> Details(int id)
```

**Ce que fait le code :**
Charge la cotation avec toutes ses relations imbriquées :
- Demande → Client
- Commande → Utilisateur, Lignes → Produit, Transitaire

**Ce qu'on montre à l'écran :**
- Cliquer "Voir" sur une cotation
- Montrer les détails complets : prix, commentaire, commande associée avec ses produits

---

## Méthode 3 — `Create()` — Créer une cotation manuellement

```csharp
public async Task<IActionResult> Create(Cotation model)
```

**Ce que fait le code :**
1. Remplit les dropdowns : liste des demandes + liste des transitaires
2. `ModelState.Remove("Demande")` et `Remove("Transitaire")` → ignore les propriétés de navigation
3. À la sauvegarde : met à jour le statut de la demande liée → "Cotation obtenue"

**Ce qu'on montre à l'écran :**
- Logisticien → "Nouvelle cotation"
- Sélectionner une demande dans le dropdown, un transitaire
- Saisir un prix et un commentaire → Sauvegarder
- Vérifier que la demande liée passe à "Cotation obtenue"

---

## Méthode 4 — `Edit()` — Modifier une cotation

```csharp
public async Task<IActionResult> Edit(int id, Cotation model)
```

**Ce que fait le code :**
Charge la cotation existante, met à jour uniquement `Prix`, `Commentaire`, `TransitaireId`.
(Pas de mise à jour de la date — elle reste la date de création initiale)

---

## Méthode 5 — `Delete()` — Supprimer une cotation

**Ce qu'on montre à l'écran :**
- Page de confirmation → Supprimer → cotation retirée de la liste

---

## Points clés à mentionner

| Concept | Explication |
|---|---|
| Cotation auto vs manuelle | Les cotations sont créées automatiquement à l'étape 4 du workflow ET peuvent être créées manuellement ici |
| `ModelState.Remove` | Évite les erreurs de validation sur les propriétés de navigation non soumises dans le formulaire |
| Lien double | Une cotation peut être liée à une Demande ET/OU à une Commande |
