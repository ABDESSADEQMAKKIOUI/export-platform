namespace PlateformeExport.Models;

public partial class Commande
{
    public int CommandeId { get; set; }
    public int UtilisateurId { get; set; }
    public DateTime DateCommande { get; set; }
    public string Statut { get; set; } = "Demande reçue";

    // Step 2 — Commercial: stock validation note
    public string? CommentaireCommercial { get; set; }

    // Step 4 — Logisticien: transport quote
    public decimal? PrixTransport { get; set; }
    public string? CommentaireTransport { get; set; }

    // Step 5 — Commercial: price offer sent to client
    public decimal? PrixOffert { get; set; }
    public string? CommentaireOffre { get; set; }

    // Step 8 — Logisticien: assigned transitaire for shipment
    public int? TransitaireId { get; set; }

    public virtual Utilisateur Utilisateur { get; set; } = null!;
    public virtual Transitaire? Transitaire { get; set; }
    public virtual ICollection<CommandeLigne> CommandeLignes { get; set; } = new List<CommandeLigne>();
    public virtual ICollection<Cotation> Cotations { get; set; } = new List<Cotation>();
}
