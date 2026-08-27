using System.ComponentModel.DataAnnotations;

namespace ITFlow.Web.Models.Account
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "Informe o e-mail.")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        [Display(Name = "E-mail cadastrado")]
        public string Email { get; set; } = string.Empty;
    }
}
