using System;
using System.Collections.Generic;

namespace PlateformeExport.Models;

public partial class Transitaire
{
    public int TransitaireId { get; set; }

    public string Nom { get; set; } = null!;

    public string Pays { get; set; } = null!;

    public string Contact { get; set; } = null!;

    public virtual ICollection<Cotation> Cotations { get; set; } = new List<Cotation>();
}
