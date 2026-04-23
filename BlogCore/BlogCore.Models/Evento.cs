using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogCore.Models
{
    public class Evento
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [Display(Name = "Nombre del Evento")]
        public string? Nombre { get; set; }
        [Required(ErrorMessage = "La descripcion es obligatoria")]
        public string? Descripcion { get; set; }

        [Display(Name = "Fecha de creacion")]
        public string? FechaCreacion { get; set; }

        [Required(ErrorMessage ="El tipo de evento es requerido")]
        public int TipoEventoId { get; set; }

        [ForeignKey("TipoEventoId")]
        public TipoEvento? TipoEvento { get; set; }


    }
}
