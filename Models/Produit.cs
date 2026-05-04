using System;
using System.Collections.Generic;

namespace PlateformeExport.Models;

public partial class Produit
{
    public int ProduitId { get; set; }

    public string Reference { get; set; } = null!;

    public string Designation { get; set; } = null!;

    public decimal Poids { get; set; }

    public string Unite { get; set; } = null!;

    public virtual ICollection<DemandesExport> DemandesExports { get; set; } = new List<DemandesExport>();
}
