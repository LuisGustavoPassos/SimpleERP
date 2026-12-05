using System.Security.Claims;

namespace SimpleERP.Services;

public sealed class EmpresaAtual : IEmpresaAtual
{
    public const string ClaimType = "empresa_id";

    public EmpresaAtual(IHttpContextAccessor httpContextAccessor)
    {
        var claimValue = httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimType);
        if (int.TryParse(claimValue, out var empresaId) && empresaId > 0)
        {
            EmpresaId = empresaId;
        }
    }

    public int? EmpresaId { get; }
}
