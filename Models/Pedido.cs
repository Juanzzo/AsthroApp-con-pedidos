using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AsthroApp.Models
{
    // Pedido representa una orden de venta
    public class Pedido
    {
        public int Id { get; set; }

        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }

        [Display(Name = "Fecha")]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Display(Name = "Método de Pago")]
        public string? MetodoPago { get; set; }

        [Display(Name = "Estado")]
        public string? Estado { get; set; }

        [Display(Name = "Recogida o Domicilio")]
        public string? TipoEntrega { get; set; }

        [Display(Name = "Usuario que crea")]
        public string? CreatedByUserId { get; set; }

        [Display(Name = "Total")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }

        public List<PedidoItem> Items { get; set; } = new List<PedidoItem>();
    }
}
