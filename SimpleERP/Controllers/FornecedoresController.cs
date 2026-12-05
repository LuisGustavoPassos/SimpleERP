using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleERP.Data;
using SimpleERP.Models;
using SimpleERP.ViewModels;

namespace SimpleERP.Controllers;

public class FornecedoresController : Controller
{
    private readonly Context _context;

    public FornecedoresController(Context context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? busca, string status = "ativos")
    {
        var query = _context.Fornecedor.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            query = query.Where(fornecedor => fornecedor.Nome.Contains(termo)
                || (fornecedor.RazaoSocial != null && fornecedor.RazaoSocial.Contains(termo))
                || (fornecedor.Documento != null && fornecedor.Documento.Contains(termo))
                || (fornecedor.Email != null && fornecedor.Email.Contains(termo)));
        }

        if (status == "ativos")
        {
            query = query.Where(fornecedor => fornecedor.Ativo);
        }
        else if (status == "inativos")
        {
            query = query.Where(fornecedor => !fornecedor.Ativo);
        }

        ViewBag.Busca = busca;
        ViewBag.Status = status;
        return View(await query.OrderBy(fornecedor => fornecedor.Nome).ToListAsync());
    }

    public IActionResult Create() => View(new FornecedorFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FornecedorFormViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        var fornecedor = new Fornecedor
        {
            Nome = viewModel.Nome.Trim(),
            RazaoSocial = NormalizeOptional(viewModel.RazaoSocial),
            Documento = NormalizeOptional(viewModel.Documento),
            Email = NormalizeOptional(viewModel.Email),
            Telefone = NormalizeOptional(viewModel.Telefone),
            Endereco = NormalizeOptional(viewModel.Endereco),
            Ativo = viewModel.Ativo
        };

        _context.Fornecedor.Add(fornecedor);
        await _context.SaveChangesAsync();
        TempData["Mensagem"] = "Fornecedor cadastrado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var fornecedor = await _context.Fornecedor.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        return fornecedor is null ? NotFound() : View(fornecedor);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var fornecedor = await _context.Fornecedor.FindAsync(id);
        if (fornecedor is null) return NotFound();

        return View(ToViewModel(fornecedor));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, FornecedorFormViewModel viewModel)
    {
        if (!ModelState.IsValid) return View(viewModel);

        var fornecedor = await _context.Fornecedor.FindAsync(id);
        if (fornecedor is null) return NotFound();

        fornecedor.Nome = viewModel.Nome.Trim();
        fornecedor.RazaoSocial = NormalizeOptional(viewModel.RazaoSocial);
        fornecedor.Documento = NormalizeOptional(viewModel.Documento);
        fornecedor.Email = NormalizeOptional(viewModel.Email);
        fornecedor.Telefone = NormalizeOptional(viewModel.Telefone);
        fornecedor.Endereco = NormalizeOptional(viewModel.Endereco);
        fornecedor.Ativo = viewModel.Ativo;

        await _context.SaveChangesAsync();
        TempData["Mensagem"] = "Fornecedor atualizado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var fornecedor = await _context.Fornecedor.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        return fornecedor is null ? NotFound() : View(fornecedor);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var fornecedor = await _context.Fornecedor.FindAsync(id);
        if (fornecedor is null) return NotFound();

        fornecedor.Ativo = false;
        await _context.SaveChangesAsync();
        TempData["Mensagem"] = "Fornecedor arquivado. Você pode reativá-lo pela edição do cadastro.";
        return RedirectToAction(nameof(Index));
    }

    private static FornecedorFormViewModel ToViewModel(Fornecedor fornecedor) => new()
    {
        Nome = fornecedor.Nome,
        RazaoSocial = fornecedor.RazaoSocial,
        Documento = fornecedor.Documento,
        Email = fornecedor.Email,
        Telefone = fornecedor.Telefone,
        Endereco = fornecedor.Endereco,
        Ativo = fornecedor.Ativo
    };

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
