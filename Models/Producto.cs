using System.ComponentModel.DataAnnotations;

namespace AsthroApp.Models
{
    // Modelo Producto
    public class Producto
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Display(Name = "Descripción")]
        public string Descripcion { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Precio")]
        public decimal Precio { get; set; }

        [Required]
        [Display(Name = "Stock")]
        public int Stock { get; set; }
    }
}
