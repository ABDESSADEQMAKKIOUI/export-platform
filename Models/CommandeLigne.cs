namespace PlateformeExport.Models;

public partial class CommandeLigne
{
    public int LigneId { get; set; }
    public int CommandeId { get; set; }
    public int ProduitId { get; set; }
    public int Quantite { get; set; }

    public virtual Commande Commande { get; set; } = null!;
    public virtual Produit Produit { get; set; } = null!;
}
