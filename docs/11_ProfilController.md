# ProfilController — Gestion du Profil Personnel

**Fichier :** `Controllers/ProfilController.cs`
**Vue :** `Views/Profil/Index.cshtml`
**Accès :** Tous les rôles connectés (Admin, Commercial, Logisticien, Client)

---

## Rôle du controller

Permet à n'importe quel utilisateur connecté de voir et modifier
ses propres informations : nom, prénom, email, et mot de passe.

---

## Méthode 1 — `Index()` GET — Afficher le profil

```csharp
public async Task<IActionResult> Index()
```

**Ce que fait le code :**
1. Récupère l'ID de l'utilisateur depuis le cookie : `User.FindFirstValue(ClaimTypes.NameIdentifier)`
2. Charge l'utilisateur depuis la base avec son rôle (`Include(u => u.Role)`)
3. Envoie l'utilisateur à la vue

**Ce qu'on montre à l'écran :**
- Cliquer sur le nom dans la navbar (n'importe quel rôle)
- Montrer le formulaire pré-rempli avec nom, prénom, email
- Montrer le badge du rôle dans l'en-tête de la carte

---

## Méthode 2 — `Index()` POST — Modifier le profil

```csharp
[HttpPost, ValidateAntiForgeryToken]
public async Task<IActionResult> Index(string nom, string prenom, string email,
                                       string? motDePasseActuel, string? nouveauMotDePasse)
```

**Ce que fait le code (étape par étape) :**

1. **Validation basique** : nom, prénom, email ne doivent pas être vides
2. **Unicité de l'email** : vérifie qu'aucun AUTRE compte n'utilise cet email
   ```csharp
   _context.Utilisateurs.AnyAsync(u => u.Email == email && u.UtilisateurId != userId)
   ```
3. **Changement de mot de passe** (optionnel) :
   - Vérifie que le mot de passe actuel est correct (compare les hash SHA256)
   - Si correct → hashe et enregistre le nouveau mot de passe
4. **Mise à jour** des champs nom, prénom, email
5. **Rafraîchissement du cookie** : crée un nouveau cookie avec le nom mis à jour
   (sans ça, le nom dans la navbar resterait l'ancien)

**Ce qu'on montre à l'écran :**
- Modifier le prénom → sauvegarder → voir le nouveau nom dans la navbar instantanément
- Essayer de changer le mot de passe avec un mauvais mot de passe actuel → message d'erreur
- Changer le mot de passe correctement → se déconnecter → reconnexion avec le nouveau MDP

---

## Points clés à mentionner

| Concept | Explication |
|---|---|
| `ClaimTypes.NameIdentifier` | ID de l'utilisateur stocké dans le cookie |
| `AnyAsync` | Vérifie si un enregistrement existe sans tout charger |
| Hash SHA256 comparé | Le MDP actuel saisi est hashé et comparé au hash en base |
| Refresh du cookie | `SignInAsync` recrée le cookie avec les nouvelles informations |
| Formulaire sans modèle typé | Paramètres individuels au lieu d'un objet complet (plus de contrôle) |
