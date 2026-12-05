using System.ComponentModel.DataAnnotations;

namespace SimpleERP.ViewModels;

public class ClienteFormViewModel
{
    [Required(ErrorMessage = "Informe o nome do cliente.")]
    [StringLength(150)]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    [StringLength(20)]
    [Display(Name = "Documento")]
    public string? Documento { get; set; }

    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [StringLength(150)]
    [Display(Name = "E-mail")]
    public string? Email { get; set; }

    [StringLength(20)]
    [Display(Name = "Telefone")]
    public string? Telefone { get; set; }

    [StringLength(250)]
    [Display(Name = "Endereço")]
    public string? Endereco { get; set; }

    [Display(Name = "Ativo")]
    public bool Ativo { get; set; } = true;
}
