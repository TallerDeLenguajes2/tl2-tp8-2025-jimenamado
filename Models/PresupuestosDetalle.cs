public class PresupuestosDetalle
{

    public Productos Producto { get; set; }
    public int Cantidad { get; set; }

    public PresupuestosDetalle(Productos producto, int cantidad)
    {
        Producto = producto;
        Cantidad = cantidad;
    }
    public PresupuestosDetalle()
    {

    }
}