# AccountController — Authentification

**Fichier :** `Controllers/AccountController.cs`
**Vues :** `Views/Account/Login.cshtml`, `Views/Account/AccessDenied.cshtml`
**Accès :** Public (pas besoin d'être connecté)

---

## Rôle du controller

Ce controller gère la connexion et la déconnexion des utilisateurs.
Il utilise l'authentification par **cookie** : quand un utilisateur se connecte,
ASP.NET crée un cookie sécurisé contenant son identité (nom, rôle, id).

---

## Méthode 1 — `Login()` GET

```csharp
public IActionResult Login() => View();
```

**Ce que fait le code :**
Affiche simplement le formulaire de connexion.

**Ce qu'on montre à l'écran :**
- Naviguer vers `/Account/Login`
- Montrer la page avec le formulaire (email + mot de passe)
- Montrer les comptes de démonstration affichés en bas de la page

---

## Méthode 2 — `Login()` POST

```csharp
public async Task<IActionResult> Login(LoginViewModel model)
```

**Ce que fait le code :**
1. Hashage du mot de passe saisi avec SHA256 (via `PasswordHelper.Hash`)
2. Recherche en base : un utilisateur avec cet email ET ce hash
3. Si trouvé → création des **Claims** (informations d'identité)
4. Création du **cookie d'authentification** (valable 8h)
5. Redirection selon le rôle :
   - Admin → `/Admin/Index`
   - Commercial → `/Dashboard/Commercial`
   - Logisticien → `/Dashboard/Logisticien`
   - Client → `/Commandes/Index`

**Ce qu'on montre à l'écran :**
- Saisir `commercial@plateforme.com` / `Admin123` → cliquer Se connecter
- Observer la redirection automatique vers le tableau de bord Commercial
- Répéter avec `client@plateforme.com` → redirection vers Mes commandes
- Tester un mauvais mot de passe → montrer le message d'erreur

---

## Méthode 3 — `Logout()` POST

```csharp
public async Task<IActionResult> Logout()
```

**Ce que fait le code :**
Supprime le cookie d'authentification et redirige vers la page de connexion.

**Ce qu'on montre à l'écran :**
- Cliquer sur le bouton "Déconnexion" dans la navbar
- Observer la redirection vers `/Account/Login`
- Vérifier qu'on ne peut plus accéder aux pages protégées

---

## Points clés à mentionner

| Concept | Explication |
|---|---|
| `[AllowAnonymous]` | Permet l'accès sans être connecté |
| `PasswordHelper.Hash()` | Hashage SHA256 — le mot de passe n'est jamais stocké en clair |
| `ClaimTypes` | Conteneur d'identité (id, nom, rôle) stocké dans le cookie |
| `SignInAsync` | Crée le cookie d'authentification |
| `SignOutAsync` | Supprime le cookie |
