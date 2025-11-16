using System.Diagnostics;
using Microsoft.AspNetCore.Authentication.OAuth.Claims;
using Microsoft.AspNetCore.Mvc;
using TP8.Models;

public class ProductosController : Controller
{
    private readonly ILogger<ProductosController> _logger;
    private IProductoRepository _productoRepository;

    public ProductosController(ILogger<ProductosController> logger)
    {
        _logger = logger;
        _productoRepository = new ProductoRepository();
    }

    [HttpGet]
    public IActionResult Index()
    {
        List<Productos> productos = _productoRepository.GetProductosRegistrados();
        return View(productos);
    }

    //Crear Producto (GET/POST)
    [HttpGet]
    public IActionResult Create()
    {
        Productos producto = new Productos();
        return View(producto);
    }

    [HttpPost]
    public IActionResult Create(Productos nuevoProducto)
    {
        _productoRepository.CrearProducto(nuevoProducto);
        return RedirectToAction("Index");
    }

    //Modificar Producto(GET/POST)
    [HttpGet]
    public IActionResult Edit(int id)       //enlace del index route id
    {
        var producto = _productoRepository.DetalleProducto(id);
        if (producto is null)
        {
            return RedirectToAction("Index");
        }
        return View(producto);
    }

    [HttpPost]
    public IActionResult Edit(Productos producto)
    {
        _productoRepository.ModificarProducto(producto);
        return RedirectToAction("Index");
    }

    //Eliminar Producto (GET/POST)

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var producto = _productoRepository.DetalleProducto(id);
        if (producto is null)
        {
            return RedirectToAction("Index");
        }
        return View(producto);
    }
    [HttpPost]
    public IActionResult DeleteConfirmed(int id)
    {
        bool resultado = _productoRepository.DeleteProducto(id);
        if (resultado)
        {
            return RedirectToAction("Index");
        }
        return RedirectToAction("Index");
    }







}
