namespace PlateformeExport.Models;

public class HistoriqueCommande
{
    public int HistoriqueId { get; set; }
    public int CommandeId { get; set; }
    public string? AncienStatut { get; set; }
    public string NouveauStatut { get; set; } = null!;
    public string ModifiePar { get; set; } = null!;
    public DateTime DateModification { get; set; } = DateTime.Now;

    public Commande? Commande { get; set; }
}
