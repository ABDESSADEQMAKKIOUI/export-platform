# CommandesController — Workflow des Commandes (8 étapes)

**Fichier :** `Controllers/CommandesController.cs`
**Vues :** `Views/Commandes/Index.cshtml`, `Details.cshtml`, `Create.cshtml`, `Print.cshtml`
**Accès :** Client, Commercial, Logisticien (chaque méthode filtre par rôle)

---

## Rôle du controller

C'est le controller central de la plateforme. Il gère un processus métier
en **8 étapes** où 3 rôles différents interviennent successivement.

```
Client       → Étape 1 : Passer la commande
Commercial   → Étape 2 : Valider le stock
Commercial   → Étape 3 : Demander les tarifs
Logisticien  → Étape 4 : Soumettre la cotation transport
Commercial   → Étape 5 : Envoyer l'offre au client
Client       → Étape 6 : Confirmer ou Rejeter
Commercial   → Étape 7 : Préparer les documents
Logisticien  → Étape 8 : Assigner un transitaire et expédier
```

---

## Méthode 1 — `Index()` — Liste filtrée par rôle + Recherche + Pagination

```csharp
public async Task<IActionResult> Index(string? search, string? statut, int page = 1)
```

**Ce que fait le code :**
- Récupère le rôle de l'utilisateur connecté via `ClaimTypes.Role`
- **Client** → voit uniquement ses propres commandes (`UtilisateurId == userId`)
- **Logisticien** → voit uniquement les commandes à partir de l'étape 4
- **Commercial** → voit toutes les commandes
- Filtre supplémentaire par statut (dropdown) et par texte (nom du client)
- Pagination de 10 éléments par page

**Ce qu'on montre à l'écran :**
- Se connecter en Client → montrer "Mes commandes" (uniquement les siennes)
- Se connecter en Commercial → montrer toutes les commandes avec filtre statut
- Filtrer par "Demande reçue" → montrer uniquement ces commandes
- Rechercher un client par nom

---

## Méthode 2 — `Details()` — Détails + Actions de l'étape courante

```csharp
public async Task<IActionResult> Details(int id)
```

**Ce que fait le code :**
1. Charge la commande avec tous ses liens : `Include(Utilisateur)`, `Include(Transitaire)`, `Include(CommandeLignes → Produit)`
2. Sécurité : si Client → vérifie que c'est bien SA commande
3. Charge la cotation liée (`ViewBag.Cotation`)
4. Charge l'historique des statuts (`ViewBag.Historique`)
5. Pour l'étape 8 → charge les transitaires et leurs disponibilités

**Ce qu'on montre à l'écran :**
- Cliquer "Voir" sur une commande
- Montrer le tracker des 8 étapes (badges colorés)
- Montrer le formulaire d'action adapté à l'étape et au rôle
- Montrer l'historique en bas de page

---

## Méthode 3 — `Create()` — Étape 1 : Client passe une commande

```csharp
[Authorize(Roles = "Client")]
public async Task<IActionResult> Create(CommandeCreateViewModel vm)
```

**Ce que fait le code :**
1. Charge la liste des produits (dropdown)
2. Reçoit un ViewModel avec plusieurs lignes (produit + quantité)
3. Supprime les lignes vides
4. Crée la `Commande` + les `CommandeLignes` en base
5. Enregistre dans l'historique : `ancienStatut = null`, `nouveauStatut = "Demande reçue"`

**Ce qu'on montre à l'écran :**
- Se connecter en Client → "Passer une commande"
- Ajouter 2 produits avec des quantités différentes
- Soumettre → apparaît dans la liste avec statut "Demande reçue"

---

## Méthode 4 — `ValiderStock()` — Étape 2 : Commercial valide

```csharp
[Authorize(Roles = "Commercial"), HttpPost]
public async Task<IActionResult> ValiderStock(int id, string? commentaire)
```

**Ce que fait le code :**
Change `Statut` de "Demande reçue" → "Stock vérifié", ajoute un commentaire, logue dans l'historique.

**Ce qu'on montre à l'écran :**
- Se connecter en Commercial → voir la commande → cliquer "Valider le stock"
- Ajouter un commentaire optionnel
- Observer le badge passer à "Stock vérifié"

---

## Méthode 5 — `DemanderTarifs()` — Étape 3 : Commercial demande les tarifs

```csharp
[Authorize(Roles = "Commercial"), HttpPost]
public async Task<IActionResult> DemanderTarifs(int id)
```

**Ce que fait le code :**
Change le statut → "Tarifs demandés". La commande apparaît maintenant dans la vue du Logisticien.

---

## Méthode 6 — `SoumettreCotation()` — Étape 4 : Logisticien soumet le prix

```csharp
[Authorize(Roles = "Logisticien"), HttpPost]
public async Task<IActionResult> SoumettreCotation(int id, decimal prixTransport, ...)
```

**Ce que fait le code :**
1. Met à jour `PrixTransport` et `CommentaireTransport` sur la commande
2. Crée un enregistrement dans la table **Cotations** (traçabilité)
3. Change le statut → "Cotation reçue"

**Ce qu'on montre à l'écran :**
- Se connecter en Logisticien → voir la commande "Tarifs demandés"
- Saisir un prix de transport (ex: 1500 €) + commentaire
- Soumettre → statut passe à "Cotation reçue"
- Montrer la carte "Cotation transport" qui apparaît sur la commande

---

## Méthode 7 — `EnvoyerOffre()` — Étape 5 : Commercial envoie l'offre

```csharp
[Authorize(Roles = "Commercial"), HttpPost]
public async Task<IActionResult> EnvoyerOffre(int id, decimal prixOffert, ...)
```

**Ce que fait le code :**
Le commercial peut ajuster le prix et l'envoyer au client. Statut → "Offre envoyée".

---

## Méthode 8 — `ConfirmerCommande()` et `RejeterCommande()` — Étape 6 : Client décide

```csharp
[Authorize(Roles = "Client"), HttpPost]
public async Task<IActionResult> ConfirmerCommande(int id)
public async Task<IActionResult> RejeterCommande(int id)
```

**Ce que fait le code :**
Vérifie que c'est bien le client propriétaire (`UtilisateurId == userId`) avant d'agir.
- Confirmer → "Confirmée"
- Rejeter → "Rejetée" (fin du processus)

**Ce qu'on montre à l'écran :**
- Se connecter en Client → voir l'offre avec le prix
- Cliquer "Confirmer" → badge vert
- Refaire avec un autre compte et cliquer "Rejeter" → badge rouge

---

## Méthode 9 — `PreparerDocuments()` — Étape 7 : Commercial prépare les docs

Statut → "Documents préparés". Simple changement de statut.

---

## Méthode 10 — `MarquerExpedition()` — Étape 8 : Logisticien expédie

```csharp
[Authorize(Roles = "Logisticien"), HttpPost]
public async Task<IActionResult> MarquerExpedition(int id, int transitaireId)
```

**Ce que fait le code :**
1. Vérifie que le transitaire sélectionné n'est pas déjà occupé sur une autre commande active
2. Assigne le transitaire à la commande
3. Met à jour la cotation avec le transitaire
4. Statut → "Expédiée" (fin du processus)

**Ce qu'on montre à l'écran :**
- Logisticien → commande "Documents préparés"
- Dropdown des transitaires : certains sont "Occupé" (désactivés), d'autres "Disponible"
- Choisir un disponible → cliquer "Expédier"
- Commande marquée "Expédiée" → processus terminé

---

## Méthode 11 — `Print()` — Fiche d'impression

```csharp
public async Task<IActionResult> Print(int id)
```

**Ce qu'on montre à l'écran :**
- Cliquer "Imprimer" sur une commande expédiée
- Une page s'ouvre sans navbar : tableau des produits, prix, transitaire, historique
- Cliquer le bouton "Imprimer" → boîte de dialogue d'impression du navigateur

---

## Méthodes privées

### `PopulateProduits()`
Charge la liste des produits dans `ViewBag.Produits` pour le dropdown de création.

### `LogHistorique(commandeId, ancienStatut, nouveauStatut)`
Insère un enregistrement dans `HistoriqueCommandes` à chaque changement de statut.
Enregistre : qui a fait le changement (`User.Identity.Name`), quand, et quoi.

---

## Points clés à mentionner

| Concept | Explication |
|---|---|
| `ClaimTypes.Role` | Récupère le rôle depuis le cookie d'auth |
| `ClaimTypes.NameIdentifier` | Récupère l'ID de l'utilisateur connecté |
| `ThenInclude` | Jointure imbriquée (lignes → produit) |
| `Forbid()` | Retourne une erreur 403 si accès non autorisé |
| `AnyAsync` | Vérifie l'existence sans charger tous les enregistrements |
| Historique auto | Chaque transition est tracée sans intervention manuelle |
