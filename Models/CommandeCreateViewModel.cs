using System.ComponentModel.DataAnnotations;

namespace PlateformeExport.Models;

public class CommandeCreateViewModel
{
    public List<LigneVM> Lignes { get; set; } = new();
}

public class LigneVM
{
    [Required]
    public int ProduitId { get; set; }

    [Required, Range(1, int.MaxValue, ErrorMessage = "La quantité doit être >= 1")]
    public int Quantite { get; set; }
}
