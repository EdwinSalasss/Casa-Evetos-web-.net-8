using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogCore.Models.ViewModels
{
    public class EventoVM
    {
        public Evento Evento { get; set; }
        public IEnumerable<SelectListItem>? ListaTipoEvento { get; set; }

    }
}
