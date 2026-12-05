using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleERP.Data;
using SimpleERP.Models;
using SimpleERP.ViewModels;

namespace SimpleERP.Controllers;

public class ClientesController : Controller
{
    private readonly Context _context;

    public ClientesController(Context context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? busca, string status = "ativos")
    {
        var query = _context.Cliente.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            query = query.Where(cliente => cliente.Nome.Contains(termo)
                || (cliente.Documento != null && cliente.Documento.Contains(termo))
                || (cliente.Email != null && cliente.Email.Contains(termo)));
        }

        if (status == "ativos")
        {
            query = query.Where(cliente => cliente.Ativo);
        }
        else if (status == "inativos")
        {
            query = query.Where(cliente => !cliente.Ativo);
        }

        ViewBag.Busca = busca;
        ViewBag.Status = status;
        return View(await query.OrderBy(cliente => cliente.Nome).ToListAsync());
    }

    public IActionResult Create() => View(new ClienteFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ClienteFormViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        var cliente = new Cliente
        {
            Nome = viewModel.Nome.Trim(),
            Documento = NormalizeOptional(viewModel.Documento),
            Email = NormalizeOptional(viewModel.Email),
            Telefone = NormalizeOptional(viewModel.Telefone),
            Endereco = NormalizeOptional(viewModel.Endereco),
            Ativo = viewModel.Ativo
        };

        _context.Cliente.Add(cliente);
        await _context.SaveChangesAsync();
        TempData["Mensagem"] = "Cliente cadastrado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var cliente = await _context.Cliente.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        return cliente is null ? NotFound() : View(cliente);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var cliente = await _context.Cliente.FindAsync(id);
        if (cliente is null) return NotFound();

        return View(ToViewModel(cliente));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ClienteFormViewModel viewModel)
    {
        if (!ModelState.IsValid) return View(viewModel);

        var cliente = await _context.Cliente.FindAsync(id);
        if (cliente is null) return NotFound();

        cliente.Nome = viewModel.Nome.Trim();
        cliente.Documento = NormalizeOptional(viewModel.Documento);
        cliente.Email = NormalizeOptional(viewModel.Email);
        cliente.Telefone = NormalizeOptional(viewModel.Telefone);
        cliente.Endereco = NormalizeOptional(viewModel.Endereco);
        cliente.Ativo = viewModel.Ativo;

        await _context.SaveChangesAsync();
        TempData["Mensagem"] = "Cliente atualizado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var cliente = await _context.Cliente.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        return cliente is null ? NotFound() : View(cliente);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var cliente = await _context.Cliente.FindAsync(id);
        if (cliente is null) return NotFound();

        cliente.Ativo = false;
        await _context.SaveChangesAsync();
        TempData["Mensagem"] = "Cliente arquivado. Você pode reativá-lo pela edição do cadastro.";
        return RedirectToAction(nameof(Index));
    }

    private static ClienteFormViewModel ToViewModel(Cliente cliente) => new()
    {
        Nome = cliente.Nome,
        Documento = cliente.Documento,
        Email = cliente.Email,
        Telefone = cliente.Telefone,
        Endereco = cliente.Endereco,
        Ativo = cliente.Ativo
    };

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
