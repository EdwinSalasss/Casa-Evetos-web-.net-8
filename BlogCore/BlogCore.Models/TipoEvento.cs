using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogCore.Models
{
    public class TipoEvento
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [Display(Name = "Nombre del Tipo de evento")]
        public string? Nombre { get; set; }

        [Required(ErrorMessage = "La descripcion es obligatoria")]
        public string? Descripcion { get; set; }

        [Display(Name = "Fecha de creacion")]
        public string? FechaCreacion { get; set; }

        [DataType(DataType.ImageUrl)]
        [Display(Name = "Imagen")]
        public string? UrlImagen { get; set; }
    }
}
