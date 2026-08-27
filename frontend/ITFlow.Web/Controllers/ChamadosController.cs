using Microsoft.AspNetCore.Mvc;
using ITFlow.Web.Models;
using System.Net.Http.Json;
using ITFlow.Web.Models.Chamados;
using ITFlow.Web.Models.Chamados.Acoes;

namespace ITFlow.Web.Controllers;

public class ChamadosController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public ChamadosController(IHttpClientFactory httpClienteFactory)
    {
        _httpClientFactory = httpClienteFactory;
    }

    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient("ITFlowAPI");
        var chamados = await client.GetFromJsonAsync<List<ChamadoViewModel>>("/api/chamados");

        return View(chamados ?? new List<ChamadoViewModel>());        
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var client = _httpClientFactory.CreateClient("ITFlowAPI");
        var chamado = await client.GetFromJsonAsync<ChamadoViewModel>($"/api/chamados/{id}");
        if (chamado == null)
        {
            return NotFound();
        }

        var historico =
        await client.GetFromJsonAsync<List<HistoricoChamadoViewModel>>(
            $"api/Chamados/{id}/historico");

        var viewModel = new ChamadoDetalhesViewModel
        {
            Chamado = chamado,
            Historico = historico ?? new List<HistoricoChamadoViewModel>()
        };

        return View(viewModel);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(AbrirChamadoViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        // Temporário até implementarmos autenticação
        model.SolicitanteId =
            Guid.Parse("3fa85f64-5717-4562-b3fc-2c963f66afa6");

        var client = _httpClientFactory.CreateClient("ITFlowAPI");
        var response = await client.PostAsJsonAsync("/api/chamados", model);
        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError(string.Empty, "Não foi possível abrir o chamado.");

            return View(model);            
        }

        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Assumir(Guid id)
    {
        var client = _httpClientFactory.CreateClient("ITFlowAPI");
        var command = new AssumirChamadoViewModel
        {
            ChamadoId = id,
            TecnicoId = Guid.Parse("3fa85f64-5717-4562-b3fc-2c963f66afa6")
        };

        var response = await client.PostAsJsonAsync($"/api/chamados/{id}/assumir", command);

        if (!response.IsSuccessStatusCode)
        {
            TempData["Error"] = "Não foi possível assumir o chamado.";
        }

        return RedirectToAction(nameof(Details), new { id });

    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IniciarAtendimento(Guid id)
    {
        var client =
            _httpClientFactory.CreateClient("ITFlowAPI");

        var command = new IniciarAtendimentoViewModel
        {
            ChamadoId = id,

            // Temporário até implementarmos autenticação
            TecnicoId = Guid.Parse(
                "3fa85f64-5717-4562-b3fc-2c963f66afa6")
        };

        var response =
            await client.PostAsJsonAsync(
                $"api/Chamados/{id}/iniciar-atendimento",
                command);

        if (!response.IsSuccessStatusCode)
        {
            TempData["Erro"] =
                "Não foi possível iniciar o atendimento.";
        }

        return RedirectToAction(
            nameof(Details),
            new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AguardarUsuario(Guid id)
    {
        var client =
            _httpClientFactory.CreateClient("ITFlowAPI");

        var command = new AguardarUsuarioViewModel
        {
            ChamadoId = id,

            // Temporário até implementarmos autenticação
            TecnicoId = Guid.Parse(
                "3fa85f64-5717-4562-b3fc-2c963f66afa6")
        };

        var response =
            await client.PostAsJsonAsync(
                $"api/Chamados/{id}/aguardar-usuario",
                command);

        if (!response.IsSuccessStatusCode)
        {
            TempData["Erro"] =
                "Não foi possível colocar o chamado como aguardando usuário.";
        }

        return RedirectToAction(
            nameof(Details),
            new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RetomarAtendimento(Guid id)
    {
        var client =
            _httpClientFactory.CreateClient("ITFlowAPI");

        var command = new RetomarAtendimentoViewModel
        {
            ChamadoId = id,

            // Temporário até implementarmos autenticação
            TecnicoId = Guid.Parse(
                "3fa85f64-5717-4562-b3fc-2c963f66afa6")
        };

        var response =
            await client.PostAsJsonAsync(
                $"api/Chamados/{id}/retomar-atendimento",
                command);

        if (!response.IsSuccessStatusCode)
        {
            TempData["Erro"] =
                "Não foi possível retomar o atendimento.";
        }

        return RedirectToAction(
            nameof(Details),
            new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Resolver(
    Guid id,
    string solucao)
    {
        var client =
            _httpClientFactory.CreateClient("ITFlowAPI");

        var command = new ResolverChamadoViewModel
        {
            ChamadoId = id,

            // Temporário até implementarmos autenticação
            TecnicoId = Guid.Parse(
                "3fa85f64-5717-4562-b3fc-2c963f66afa6"),

            Solucao = solucao
        };

        var response =
            await client.PostAsJsonAsync(
                $"api/Chamados/{id}/resolver",
                command);

        if (!response.IsSuccessStatusCode)
        {
            TempData["Erro"] =
                "Não foi possível resolver o chamado.";
        }

        return RedirectToAction(
            nameof(Details),
            new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Fechar(Guid id)
    {
        var client =
            _httpClientFactory.CreateClient("ITFlowAPI");

        var command = new FecharChamadoViewModel
        {
            ChamadoId = id,

            // Temporário até implementarmos autenticação
            UsuarioId = Guid.Parse(
                "3fa85f64-5717-4562-b3fc-2c963f66afa6")
        };

        var response =
            await client.PostAsJsonAsync(
                $"api/Chamados/{id}/fechar",
                command);

        if (!response.IsSuccessStatusCode)
        {
            TempData["Erro"] =
                "Não foi possível fechar o chamado.";
        }

        return RedirectToAction(
            nameof(Details),
            new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancelar(
    Guid id,
    string motivo)
    {
        var client =
            _httpClientFactory.CreateClient("ITFlowAPI");

        var command = new CancelarChamadoViewModel
        {
            ChamadoId = id,

            // Temporário até implementarmos autenticação
            UsuarioId = Guid.Parse(
                "3fa85f64-5717-4562-b3fc-2c963f66afa6"),

            Motivo = motivo
        };

        var response =
            await client.PostAsJsonAsync(
                $"api/Chamados/{id}/cancelar",
                command);

        if (!response.IsSuccessStatusCode)
        {
            TempData["Erro"] =
                "Não foi possível cancelar o chamado.";
        }

        return RedirectToAction(
            nameof(Details),
            new { id });
    }

    [HttpGet]
    public IActionResult MeusChamados()
    {
        return View();
    }

    [HttpGet]
    public IActionResult MeusAtendimentos()
    {
        return View();
    }

}
