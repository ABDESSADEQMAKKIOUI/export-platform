using System;
using System.Collections.Generic;

namespace PlateformeExport.Models;

public partial class Utilisateur
{
    public int UtilisateurId { get; set; }

    public int RoleId { get; set; }

    public string Nom { get; set; } = null!;

    public string Prenom { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string MotDePasse { get; set; } = null!;

    public virtual ICollection<DemandesExport> DemandesExports { get; set; } = new List<DemandesExport>();

    public virtual Role Role { get; set; } = null!;
}
