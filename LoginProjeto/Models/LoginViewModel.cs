using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace LoginProjeto.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Coloque seu Email")]
        [EmailAddress(ErrorMessage = "Email Inválido")]

        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Coloque sua Senha")]
        [DataType(DataType.Password)]

        public string Senha { get; set; } = string.Empty;
    }
}
