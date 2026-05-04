using System;
using System.Collections.Generic;

namespace PlateformeExport.Models;

public partial class Client
{
    public int ClientId { get; set; }

    public string Nom { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Pays { get; set; } = null!;

    public string Telephone { get; set; } = null!;

    public virtual ICollection<DemandesExport> DemandesExports { get; set; } = new List<DemandesExport>();
}
