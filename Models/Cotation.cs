using System;
using System.Collections.Generic;

namespace PlateformeExport.Models;

public partial class Cotation
{
    public int CotationId { get; set; }

    public int? DemandeId { get; set; }

    public int? CommandeId { get; set; }

    public int? TransitaireId { get; set; }

    public decimal Prix { get; set; }

    public DateTime DateCotation { get; set; }

    public string? Commentaire { get; set; }

    public virtual DemandesExport? Demande { get; set; }

    public virtual Commande? Commande { get; set; }

    public virtual Transitaire? Transitaire { get; set; }
}
