using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogCore.Models
{
    public class HistorialReserva
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El estado es obligatorio")]
        public int EstadoReservaId { get; set; }

        [ForeignKey("EstadoReservaId")]
        public EstadoReserva? EstadoReserva { get; set; }

        public string? Observaciones { get; set; }

        public DateTime FechaCambio { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "El usuario es requerido")]
        public string UsuarioId { get; set; }

        [ForeignKey("UsuarioId")]
        public ApplicationUser Usuario { get; set; }
    }
}
