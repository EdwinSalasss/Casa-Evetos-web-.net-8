using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogCore.Models
{
    public class ReservaDetalle
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage ="La reserva es obligatoria")]
        public int ReservaId { get; set; }

        [ForeignKey("ReservaId")]
        public Reserva? Reserva { get; set; }

        [Required(ErrorMessage ="El articulo es obligatorio")]
        public int ArticuloId { get; set; }

        [ForeignKey("ArticuloId")]
        public Articulo? Articulo { get; set; }

        [Required(ErrorMessage ="La cantidad es obligatoria")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public int Cantidad { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Precio { get; set; }

        [NotMapped]
        public decimal Subtotal => Cantidad * Precio;
    }
}
