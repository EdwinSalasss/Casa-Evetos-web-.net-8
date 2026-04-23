using BlogCore.AccesoDatos.Data.Repository.IRepository;
using BlogCore.Data;
using BlogCore.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogCore.AccesoDatos.Data.Repository
{
    public class TipoEventoRepository : Repository<TipoEvento>, ITipoEventoRepository
    {
        private readonly ApplicationDbContext _db;

        public TipoEventoRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public IQueryable<TipoEvento> AsQueryable()
        {
            return _db.Set<TipoEvento>().AsQueryable();
        }

        public IEnumerable<SelectListItem> GetListaTipoEvento()
        {
            return _db.TipoEvento.Select(i => new SelectListItem()
            {
                Text = i.Nombre,
                Value = i.Id.ToString()
            });
        }

        public void Update(TipoEvento tipoEvento)
        {
            var objDesdeDb = _db.TipoEvento.FirstOrDefault(s => s.Id == tipoEvento.Id);
            objDesdeDb.Nombre = tipoEvento.Nombre;
            objDesdeDb.Descripcion = tipoEvento.Descripcion;
            objDesdeDb.UrlImagen = tipoEvento.UrlImagen;

            //_db.SaveChanges();
        }
    }
}
