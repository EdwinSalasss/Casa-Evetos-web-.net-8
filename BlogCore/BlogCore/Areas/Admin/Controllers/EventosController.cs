using BlogCore.AccesoDatos.Data.Repository.IRepository;
using BlogCore.Models;
using BlogCore.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogCore.Areas.Admin.Controllers
{
    [Authorize(Roles = "Administrador")]
    [Area("Admin")]
    public class EventosController : Controller
    {
        private readonly IContenedorTrabajo _contenedorTrabajo;

        public EventosController(IContenedorTrabajo contenedorTrabajo)
        {
            _contenedorTrabajo = contenedorTrabajo;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Create()
        {
            EventoVM EvenVM = new EventoVM()
            {
                Evento = new Models.Evento(),
                ListaTipoEvento = _contenedorTrabajo.TipoEvento.GetListaTipoEvento()
            };
            return View(EvenVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(EventoVM evenVM)
        {
            if (ModelState.IsValid)
            {
                //Logica para guardar en BD
                evenVM.Evento.FechaCreacion = DateTime.Now.ToString();
                _contenedorTrabajo.Evento.Add(evenVM.Evento);
                _contenedorTrabajo.Save();
                return RedirectToAction(nameof(Index));
            }
            evenVM.ListaTipoEvento = _contenedorTrabajo.TipoEvento.GetListaTipoEvento();
            return View(evenVM);
        }

        [HttpGet]
        public IActionResult Edit(int? id)
        {
            EventoVM EvenVM = new EventoVM()
            {
                Evento = new Models.Evento(),
                ListaTipoEvento = _contenedorTrabajo.TipoEvento.GetListaTipoEvento()
            };

            if (id != null)
            {
                EvenVM.Evento = _contenedorTrabajo.Evento.Get(id.GetValueOrDefault());
            }

            return View(EvenVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(EventoVM evenVM)
        {
            if (ModelState.IsValid)
            {
                //Logica para guardar en BD
                evenVM.Evento.FechaCreacion = DateTime.Now.ToString();
                _contenedorTrabajo.Evento.Update(evenVM.Evento);
                _contenedorTrabajo.Save();
                return RedirectToAction(nameof(Index));
            }
            evenVM.ListaTipoEvento = _contenedorTrabajo.TipoEvento.GetListaTipoEvento();
            return View(evenVM);
        }


        #region Llamados a la API
        [HttpGet]
        public IActionResult GetAll()
        {
            return Json(new { data = _contenedorTrabajo.Evento.GetAll(includeProperties : "TipoEvento") });
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var eventoDesdeBd = _contenedorTrabajo.Evento.Get(id);
            if (eventoDesdeBd == null)
            {
                return Json(new { success = false, message = "Error borrando evento" });
            }

            _contenedorTrabajo.Evento.Remove(eventoDesdeBd);
            _contenedorTrabajo.Save();
            return Json(new { success = true, message = "Evento Borrado Correctamente" });
        }
        #endregion


    }
}
