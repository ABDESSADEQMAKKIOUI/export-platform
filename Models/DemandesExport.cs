using System;
using System.Collections.Generic;

namespace PlateformeExport.Models;

public partial class DemandesExport
{
    public int DemandeId { get; set; }

    public int ClientId { get; set; }

    public int ProduitId { get; set; }

    public int UtilisateurId { get; set; }

    public int Quantite { get; set; }

    public DateTime DateDemande { get; set; }

    public string Statut { get; set; } = null!;

    public virtual Client Client { get; set; } = null!;

    public virtual ICollection<Cotation> Cotations { get; set; } = new List<Cotation>();

    public virtual Produit Produit { get; set; } = null!;

    public virtual Utilisateur Utilisateur { get; set; } = null!;
}
