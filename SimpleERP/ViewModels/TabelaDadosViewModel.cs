namespace SimpleERP.ViewModels;

public sealed class TabelaDadosViewModel
{
    public string MensagemVazia { get; init; } = "Nenhum registro encontrado.";
    public IReadOnlyList<TabelaColunaViewModel> Colunas { get; init; } = [];
    public IReadOnlyList<TabelaLinhaViewModel> Linhas { get; init; } = [];
}

public sealed class TabelaColunaViewModel
{
    public string Titulo { get; init; } = string.Empty;
}

public sealed class TabelaLinhaViewModel
{
    public int Id { get; init; }
    public IReadOnlyList<TabelaCelulaViewModel> Celulas { get; init; } = [];
    public IReadOnlyList<TabelaAcaoViewModel> Acoes { get; init; } = [];
}

public sealed class TabelaCelulaViewModel
{
    public string? Texto { get; init; }
    public string? BadgeClasse { get; init; }
}

public sealed class TabelaAcaoViewModel
{
    public string Texto { get; init; } = string.Empty;
    public string Acao { get; init; } = string.Empty;
    public string Classe { get; init; } = "btn-outline-secondary";
}
