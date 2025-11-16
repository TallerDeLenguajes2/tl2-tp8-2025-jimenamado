namespace TP8.Models;
public class Presupuestos
{
    public int IdPresupuesto { get; set; }
    public string NombreDestinatario { get; set; }
    public DateTime FechaCreacion { get; set; }
    public List<PresupuestosDetalle> Detalle { get; set; }

    public Presupuestos(int idPresupuesto, string nombreDestinatario, DateTime fechaCreacion, List<PresupuestosDetalle> detalle)
    {
        IdPresupuesto = idPresupuesto;
        NombreDestinatario = nombreDestinatario;
        FechaCreacion = fechaCreacion;
        Detalle = detalle;
    }

    public Presupuestos()
    {

    }

    public double MontoPresupuesto()
    {
        double montoTotal = 0;
        foreach (var detalleX in Detalle)
        {
            montoTotal = montoTotal + (detalleX.Cantidad * detalleX.Producto.Precio);
        }
        return montoTotal;
    }

    public double MontoPresupuestoConIva()
    {
        double totalConIva = MontoPresupuesto() * 1.21;
        return totalConIva;
    }

    public int CantidadProductos()
    {
        int cantidadProductos = 0;
        foreach (var detalleX in Detalle)
        {
            cantidadProductos = cantidadProductos + detalleX.Cantidad;
        }
        return cantidadProductos;
    }
}