using BlogCore.AccesoDatos.Data.Repository.IRepository;
using BlogCore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogCore.Areas.Admin.Controllers
{
    [Authorize(Roles = "Administrador")]
    [Area("Admin")]
    public class TipoEventosController : Controller
    {
        private readonly IContenedorTrabajo _contenedorTrabajo;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public TipoEventosController(IContenedorTrabajo contenedorTrabajo, IWebHostEnvironment hostingEnvironment)
        {
            _contenedorTrabajo = contenedorTrabajo;
            _hostingEnvironment = hostingEnvironment;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        //[AllowAnonymous] -> sirve para permitir acceder a ciertos metodos a pesar de la restrincion
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TipoEvento tipoEvento)
        {
            if (ModelState.IsValid)
            {
                string rutaPrincipal = _hostingEnvironment.WebRootPath;
                var archivos = HttpContext.Request.Form.Files;
                if (tipoEvento.Id == 0 && archivos.Count() > 0)
                {
                    //Nuevo tipo evento - para crear imagenes unicas y no reemplazables
                    string nombreArchivo = Guid.NewGuid().ToString();
                    var subidas = Path.Combine(rutaPrincipal, @"imagenes\tipoeventos");
                    var extension = Path.GetExtension(archivos[0].FileName);

                    using (var fileStreams = new FileStream(Path.Combine(subidas, nombreArchivo + extension), FileMode.Create))
                    {
                        archivos[0].CopyTo(fileStreams);
                    }

                    tipoEvento.UrlImagen = @"\imagenes\tipoeventos\" + nombreArchivo + extension;
                    tipoEvento.FechaCreacion = DateTime.Now.ToString();

                    _contenedorTrabajo.TipoEvento.Add(tipoEvento);
                    _contenedorTrabajo.Save();

                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ModelState.AddModelError("Imagen", "Debes seleccionar una imagen");
                }

            }
            return View(tipoEvento);








            //if (ModelState.IsValid)
            //{
            //    //Logica para guardar en BD
            //    _contenedorTrabajo.TipoEvento.Add(tipoEvento);
            //    _contenedorTrabajo.Save();
            //    return RedirectToAction(nameof(Index));
            //}
            //return View(tipoEvento);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            TipoEvento tipoEvento = new TipoEvento();
            tipoEvento = _contenedorTrabajo.TipoEvento.Get(id);
            if (tipoEvento == null)
            {
                return NotFound();
            }
            return View(tipoEvento);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(TipoEvento tipoEvento)
        {
            if (ModelState.IsValid)
            {
                string rutaPrincipal = _hostingEnvironment.WebRootPath;
                var archivos = HttpContext.Request.Form.Files;

                var tipoeventoDesdeBd = _contenedorTrabajo.TipoEvento.Get(tipoEvento.Id);

                if (archivos.Count() > 0)
                {
                    //Nueva imagen para el articulo - para crear imagenes unicas y no reemplazables
                    string nombreArchivo = Guid.NewGuid().ToString();
                    var subidas = Path.Combine(rutaPrincipal, @"imagenes\tipoeventos");
                    var extension = Path.GetExtension(archivos[0].FileName);
                    var nuevaExtension = Path.GetExtension(archivos[0].FileName);

                    var rutaImagen = Path.Combine(rutaPrincipal, tipoeventoDesdeBd.UrlImagen.TrimStart('\\'));

                    if (System.IO.File.Exists(rutaImagen))
                    {
                        System.IO.File.Delete(rutaImagen);
                    }

                    //Nuevamente subir el archivo
                    using (var fileStreams = new FileStream(Path.Combine(subidas, nombreArchivo + extension), FileMode.Create))
                    {
                        archivos[0].CopyTo(fileStreams);
                    }

                    tipoEvento.UrlImagen = @"\imagenes\tipoeventos\" + nombreArchivo + extension;
                    tipoEvento.FechaCreacion = DateTime.Now.ToString();

                    _contenedorTrabajo.TipoEvento.Update(tipoEvento);
                    _contenedorTrabajo.Save();

                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    //Aqui seria cuando la imagen ya existe y se conserva
                    tipoEvento.UrlImagen = tipoeventoDesdeBd.UrlImagen;

                }

                _contenedorTrabajo.TipoEvento.Update(tipoEvento);
                _contenedorTrabajo.Save();

                return RedirectToAction(nameof(Index));
            }
            return View(tipoEvento);





            //if (ModelState.IsValid)
            //{
            //    //Logica para actualizar en BD
            //    _contenedorTrabajo.TipoEvento.Update(tipoEvento);
            //    _contenedorTrabajo.Save();
            //    return RedirectToAction(nameof(Index));
            //}
            //return View(tipoEvento);
        }


        #region Llamados a la API
        [HttpGet]
        public IActionResult GetAll()
        {
            return Json(new { data = _contenedorTrabajo.TipoEvento.GetAll() });
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var objFromDb = _contenedorTrabajo.TipoEvento.Get(id);
            string rutaDirectorioPrincipal = _hostingEnvironment.WebRootPath;
            var rutaImagen = Path.Combine(rutaDirectorioPrincipal, objFromDb.UrlImagen.TrimStart('\\'));

            if (System.IO.File.Exists(rutaImagen))
            {
                System.IO.File.Delete(rutaImagen);
            }

            if (objFromDb == null)
            {
                return Json(new { success = false, message = "Error borrando tipo de evento" });
            }

            _contenedorTrabajo.TipoEvento.Remove(objFromDb);
            _contenedorTrabajo.Save();
            return Json(new { success = true, message = "Tipo de evento Borrado Correctamente" });
        }
        #endregion

    }
}
