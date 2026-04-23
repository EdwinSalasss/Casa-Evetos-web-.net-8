using BlogCore.AccesoDatos.Data.Repository.IRepository;
using BlogCore.Data;
using BlogCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogCore.AccesoDatos.Data.Repository
{
    public class EventoRepository : Repository<Evento>, IEventoRepository
    {
        private readonly ApplicationDbContext _db;

        public EventoRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(Evento evento)
        {
            var objDesdeDb = _db.Evento.FirstOrDefault(s => s.Id == evento.Id);
            objDesdeDb.Nombre = evento.Nombre;
            objDesdeDb.Descripcion = evento.Descripcion;
            objDesdeDb.TipoEventoId = evento.TipoEventoId;

            //_db.SaveChanges();
        }
    }
}
