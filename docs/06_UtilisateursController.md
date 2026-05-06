# UtilisateursController — Gestion des Utilisateurs

**Fichier :** `Controllers/UtilisateursController.cs`
**Vues :** `Views/Utilisateurs/Index.cshtml`, `Create.cshtml`, `Edit.cshtml`, `Delete.cshtml`
**Accès :** Admin uniquement

---

## Rôle du controller

Permet à l'Admin de créer et gérer les comptes utilisateurs de la plateforme.
Chaque utilisateur a un rôle : Admin, Commercial, Logisticien ou Client.

---

## Méthode 1 — `Index()` — Liste des utilisateurs

```csharp
public async Task<IActionResult> Index()
```

**Ce que fait le code :**
Charge tous les utilisateurs avec leur rôle via un `Include` (jointure SQL).

```csharp
var users = await _context.Utilisateurs.Include(u => u.Role).ToListAsync();
```

**Ce qu'on montre à l'écran :**
- Se connecter en Admin → dashboard → "Gérer Utilisateurs"
- Montrer la liste : nom, email, rôle de chaque utilisateur

---

## Méthode 2 — `Create()` — Créer un utilisateur

```csharp
public async Task<IActionResult> Create(Utilisateur model, string MotDePassePlain)
```

**Ce que fait le code :**
1. Reçoit le mot de passe en **clair** (champ séparé, pas dans le modèle)
2. Hash le mot de passe avec SHA256 : `PasswordHelper.Hash(MotDePassePlain)`
3. Charge la liste des rôles dans un `SelectList` pour le dropdown
4. INSERT SQL

**Ce qu'on montre à l'écran :**
- Cliquer "Nouvel utilisateur"
- Remplir : Prénom = "Alice", Nom = "Martin", Email = "alice@test.com", Rôle = Client, MDP = "Test123"
- Sauvegarder → apparaît dans la liste
- Montrer que le mot de passe est hashé dans la base (pas lisible)

---

## Méthode 3 — `Edit()` — Modifier un utilisateur

```csharp
public async Task<IActionResult> Edit(int id, Utilisateur model, string? MotDePassePlain)
```

**Ce que fait le code :**
- Charge l'utilisateur existant (`FindAsync`)
- Met à jour nom, prénom, email, rôle
- Si un nouveau mot de passe est fourni → le hasher et mettre à jour
- Si le champ mot de passe est vide → **conserver l'ancien**

**Ce qu'on montre à l'écran :**
- Modifier le rôle d'un utilisateur (ex: passer de Client à Commercial)
- Laisser le mot de passe vide → montrer qu'il est conservé

---

## Méthode 4 — `Delete()` — Supprimer un utilisateur

**Ce qu'on montre à l'écran :**
- Page de confirmation avec le nom et rôle
- Confirmer → utilisateur supprimé

---

## Points clés à mentionner

| Concept | Explication |
|---|---|
| `PasswordHelper.Hash()` | SHA256 : mot de passe stocké en hash, jamais en clair |
| `SelectList` + `ViewBag.Roles` | Remplit le dropdown des rôles dans la vue |
| Mot de passe optionnel à l'édition | Si vide → on garde l'ancien hash, sinon on hashe le nouveau |
| `Include(u => u.Role)` | Jointure EF pour charger le nom du rôle avec l'utilisateur |
