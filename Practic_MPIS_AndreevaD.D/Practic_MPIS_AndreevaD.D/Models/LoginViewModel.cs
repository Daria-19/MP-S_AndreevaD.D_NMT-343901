using System.ComponentModel.DataAnnotations;

namespace Practic_MPIS_AndreevaD.D_.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Заполните поле E-mail")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Заполните поле Пароль")]
        public string Password { get; set; }
    }
}
