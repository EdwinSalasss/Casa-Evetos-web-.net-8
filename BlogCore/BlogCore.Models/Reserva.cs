using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogCore.Models
{
    public class Reserva
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Fecha de creacion")]
        public string? FechaCreacion { get; set; }

        [Required(ErrorMessage = "El cliente es obligatorio")]
        public string ApplicationUserId { get; set; }

        [ForeignKey("ApplicationUserId")]
        public ApplicationUser? Usuario { get; set; }

        [Required(ErrorMessage ="El evento es obligatorio")]
        public int EventoId { get; set; }

        [ForeignKey("EventoId")]
        public Evento? Evento { get; set; }

        [Required(ErrorMessage ="El estado es obligatorio")]
        public int EstadoReservaId { get; set; }

        [ForeignKey("EstadoReservaId")]
        public EstadoReserva? EstadoReserva { get; set; }

    }
}
