using BlogCore.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogCore.AccesoDatos.Data.Repository.IRepository
{
    public interface ITipoEventoRepository : IRepository<TipoEvento>
    {
        void Update(TipoEvento tipoEvento);

        IEnumerable<SelectListItem> GetListaTipoEvento();

        //Metodo para el buscador
        IQueryable<TipoEvento> AsQueryable();
    }
}
