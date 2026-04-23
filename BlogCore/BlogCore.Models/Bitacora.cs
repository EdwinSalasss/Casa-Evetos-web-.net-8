using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogCore.Models
{
    public class Bitacora
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage ="El usuario es requerido")]
        public string UsuarioId { get; set; }

        [ForeignKey("UsuarioId")]
        public ApplicationUser Usuario { get; set; }

        [Required]
        [MaxLength(100)]
        public string? Accion { get; set; } // Ej: "Crear", "Actualizar", "Eliminar"

        [MaxLength(100)]
        public string? Entidad { get; set; } // Ej: "Reserva", "Articulo", "Evento"

        public string? Descripcion { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;
    }
}
