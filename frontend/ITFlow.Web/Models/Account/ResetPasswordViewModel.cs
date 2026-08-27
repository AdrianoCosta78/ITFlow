using System.ComponentModel.DataAnnotations;

namespace ITFlow.Web.Models.Account
{
    public class ResetPasswordViewModel
    {
        public string Token { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe a nova senha.")]
        [MinLength(8, ErrorMessage = "A senha deve possuir no mínimo 8 caracteres.")]
        [DataType(DataType.Password)]
        [Display(Name = "Nova senha")]
        public string NovaSenha { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirme a nova senha.")]
        [DataType(DataType.Password)]
        [Compare(
            nameof(NovaSenha),
            ErrorMessage = "As senhas informadas não são iguais.")]
        [Display(Name = "Confirmar nova senha")]
        public string ConfirmarNovaSenha { get; set; } = string.Empty;
    }
}
