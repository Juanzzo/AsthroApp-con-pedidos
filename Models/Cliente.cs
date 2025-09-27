using System.ComponentModel.DataAnnotations;

namespace AsthroApp.Models
{
    // Modelo Cliente con validaciones
    public class Cliente
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Documento")]
        public string Documento { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Display(Name = "Teléfono")]
        public string Telefono { get; set; } = string.Empty;

        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Dirección")]
        public string Direccion { get; set; } = string.Empty;
    }
}
