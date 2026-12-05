namespace SimpleERP.Services;

/// <summary>
/// Identifica a empresa ativa na requisição atual. O valor fica ausente até que
/// a autenticação estabeleça a claim "empresa_id" para o usuário.
/// </summary>
public interface IEmpresaAtual
{
    int? EmpresaId { get; }
}
