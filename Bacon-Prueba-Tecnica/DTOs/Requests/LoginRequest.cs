using System.ComponentModel.DataAnnotations;

namespace Bacon_Prueba_Tecnica.DTOs.Requests
{
    public class LoginRequest
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
