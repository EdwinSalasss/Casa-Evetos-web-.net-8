using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BlogCore.Models;
using BlogCore.AccesoDatos.Data.Repository.IRepository;
using BlogCore.Models.ViewModels;
using System.Drawing.Printing;

namespace BlogCore.Areas.Cliente.Controllers;

[Area("Cliente")]
public class HomeController : Controller
{
    //private readonly ILogger<HomeController> _logger;

    //public HomeController(/*ILogger<HomeController> logger*/)
    //{
    //    //_logger = logger;
    //}

    private readonly IContenedorTrabajo _contenedorTrabajo;

    public HomeController(IContenedorTrabajo contenedorTrabajo)
    {
        _contenedorTrabajo = contenedorTrabajo;
    }


    //primera version sin paginacion
    //[HttpGet]
    //public IActionResult Index()
    //{
    //    HomeVM homeVM = new HomeVM()
    //    {
    //        Sliders = _contenedorTrabajo.Slider.GetAll(),
    //        ListaTipoEvento = _contenedorTrabajo.TipoEvento.GetAll()

    //    };

    //    //Esta linea es para saber si estamos en el home o no
    //    ViewBag.IsHome = true;

    //    return View(homeVM);
    //}

    //segunda version con paginacion
    [HttpGet]
    public IActionResult Index(int page = 1, int pageSize = 3)
    {
        var tipoEventos = _contenedorTrabajo.TipoEvento.AsQueryable();
        //paginar resultados
        var paginatedEntries = tipoEventos.Skip((page - 1) * pageSize).Take(pageSize);

        HomeVM homeVM = new HomeVM()
        {
            Sliders = _contenedorTrabajo.Slider.GetAll(),
            ListaTipoEvento = paginatedEntries.ToList(),
            PageIndex = page,
            TotalPages = (int)Math.Ceiling(tipoEventos.Count() / (double)pageSize)
        };

        //Esta linea es para saber si estamos en el home o no
        ViewBag.IsHome = true;

        return View(homeVM);
    }


    //Para buscar
    [HttpGet]
    public IActionResult ResultadoBusqueda(string searchString, int page = 1, int pageSize = 3)
    {
        var tipoEventos = _contenedorTrabajo.TipoEvento.AsQueryable();

        //filtrar por titulo si hay un termino de busqueda
        if (!string.IsNullOrEmpty(searchString))
        {
            tipoEventos = tipoEventos.Where(e => e.Nombre.Contains(searchString));
        }

        //paginar resultados
        var paginatedEntries = tipoEventos.Skip((page -1) * pageSize).Take(pageSize);

        //crear el modelo de la vista
        var model = new ListaPaginada<TipoEvento>(paginatedEntries.ToList(), tipoEventos.Count(), page, pageSize, searchString);
        return View(model);
    }

    [HttpGet]
    public IActionResult Detalle(int id)
    {
        var tipoeventoDesdeBd = _contenedorTrabajo.TipoEvento.Get(id);

        return View(tipoeventoDesdeBd);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [HttpGet]
    public IActionResult InformacionContacto()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
