public class Productos
{
    public int IdProducto { get; set; }
    public string Descripcion { get; set; }
    public int Precio { get; set; }

    public Productos()
    {

    }

    public Productos(int idProducto, string descripcion, int precio)
    {
        IdProducto = idProducto;
        Descripcion = descripcion;
        Precio = precio;
    }
}