using ITFlow.Web.Models.Account;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using ITFlow.Web.Models.Account;

namespace ITFlow.Web.Controllers;

public class AccountController : Controller
{
    // =========================
    // LOGIN
    // =========================

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        UsuarioLogadoViewModel usuario;

        switch (model.Email.ToLower())
        {
            case "usuario@itflow.com":
                usuario = new UsuarioLogadoViewModel
                {
                    Id = Guid.NewGuid(),
                    Nome = "João Usuário",
                    Email = model.Email,
                    Perfil = "Usuario"
                };
                break;

            case "tecnico@itflow.com":
                usuario = new UsuarioLogadoViewModel
                {
                    Id = Guid.NewGuid(),
                    Nome = "Carlos Técnico",
                    Email = model.Email,
                    Perfil = "Tecnico"
                };
                break;

            case "admin@itflow.com":
                usuario = new UsuarioLogadoViewModel
                {
                    Id = Guid.NewGuid(),
                    Nome = "Ana Administradora",
                    Email = model.Email,
                    Perfil = "Administrador"
                };
                break;

            case "master@itflow.com":
                usuario = new UsuarioLogadoViewModel
                {
                    Id = Guid.NewGuid(),
                    Nome = "Master ITFlow",
                    Email = model.Email,
                    Perfil = "Master"
                };
                break;

            default:
                ModelState.AddModelError(
                    string.Empty,
                    "Usuário não encontrado na simulação.");

                return View(model);
        }

        HttpContext.Session.SetString(
            "UsuarioLogado",
            JsonSerializer.Serialize(usuario));

        return RedirectToAction("Index", "Home");
    }


    // =========================
    // CADASTRO
    // =========================

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        // Cadastro será integrado ao backend posteriormente.

        TempData["Mensagem"] =
            "Cadastro realizado com sucesso.";

        return RedirectToAction(nameof(Login));
    }


    // =========================
    // ESQUECI MINHA SENHA
    // =========================

    [HttpGet]
    public IActionResult ForgotPassword()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ForgotPassword(
        ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        // Futuramente:
        // 1. API verifica o usuário
        // 2. gera token
        // 3. envia e-mail

        return RedirectToAction(
            nameof(ForgotPasswordConfirmation));
    }

    [HttpGet]
    public IActionResult ForgotPasswordConfirmation()
    {
        return View();
    }


    // =========================
    // REDEFINIR SENHA
    // =========================

    [HttpGet]
    public IActionResult ResetPassword(
        string? token,
        string? email)
    {
        var model = new ResetPasswordViewModel
        {
            Token = token ?? string.Empty,
            Email = email ?? string.Empty
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ResetPassword(
        ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        // Redefinição real será integrada
        // ao backend posteriormente.

        return RedirectToAction(
            nameof(ResetPasswordConfirmation));
    }

    [HttpGet]
    public IActionResult ResetPasswordConfirmation()
    {
        return View();
    }

    [HttpGet]
    public IActionResult MeuPerfil()
    {
        return View();
    }
}
