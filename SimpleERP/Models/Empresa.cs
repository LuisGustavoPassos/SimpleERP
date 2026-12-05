using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimpleERP.Models;

[Table("Empresa")]
public class Empresa
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome da empresa.")]
    [StringLength(150)]
    [Display(Name = "Nome da empresa")]
    public string Nome { get; set; } = string.Empty;

    [StringLength(20)]
    [Display(Name = "Documento")]
    public string? Documento { get; set; }

    [Required]
    [StringLength(3, MinimumLength = 3)]
    [Display(Name = "Moeda")]
    public string Moeda { get; set; } = "BRL";

    [Required]
    [StringLength(64)]
    [Display(Name = "Fuso horário")]
    public string FusoHorario { get; set; } = "America/Sao_Paulo";

    [Required]
    [StringLength(10)]
    [Display(Name = "Idioma")]
    public string Idioma { get; set; } = "pt-BR";
}
