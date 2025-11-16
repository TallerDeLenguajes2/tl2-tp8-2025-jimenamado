using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TP8.Models;


public class PresupuestosController : Controller
{
    private readonly ILogger<PresupuestosController> _logger;
    private IPresupuestosRepository _presupuestosRepository;

    public PresupuestosController(ILogger<PresupuestosController> logger)
    {
        _logger = logger;

        _presupuestosRepository = new PresupuestosRepository();
    }

    [HttpGet]
    public IActionResult Index()
    {
        List<Presupuestos> presupuestos = _presupuestosRepository.GetPresupuestosRegistrados();
        return View(presupuestos);
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        if (id <= 0)
        {
            return RedirectToAction("Index");
        }

        var presupuesto = _presupuestosRepository.DetallePresupuesto(id);

        if (presupuesto == null)
        {
            return RedirectToAction("Index");
        }

        return View(presupuesto);
    }

    //Crear Presupuesto (GET/POST)
    [HttpGet]
    public IActionResult Create()
    {
        Presupuestos presupuesto = new Presupuestos();
        return View(presupuesto);
    }

    [HttpPost]
    public IActionResult Create(Presupuestos nuevoPresupuesto)
    {
        _presupuestosRepository.CrearPresupuesto(nuevoPresupuesto);
        return RedirectToAction("Index");

    }

    //Editar Presupuesto (GET/POST)
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var presupuesto = _presupuestosRepository.GetPresupuestoById(id);
        if (presupuesto is null)
        {
            return RedirectToAction("Index");
        }
        return View(presupuesto);
    }
    [HttpPost]
    public IActionResult Edit(Presupuestos presupuesto)
    {
        _presupuestosRepository.ModificarPresupuesto(presupuesto);
        return RedirectToAction("Index");
    }

    //Delete Presupuesto (GET/POST)
    [HttpGet]
    public IActionResult Delete(int id)
    {
        var presupuesto = _presupuestosRepository.GetPresupuestoById(id);
        if (presupuesto is null)
        {
            return RedirectToAction("Index");
        }
        return View(presupuesto);
    }

    [HttpPost]
    public IActionResult DeleteConfirmed(int id)
    {
        _presupuestosRepository.DeletePresupuesto(id);
        return RedirectToAction("Index");
    }
    



}
