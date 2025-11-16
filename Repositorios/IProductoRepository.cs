using TP8.Models;
public interface IProductoRepository
{
    public void CrearProducto(Productos nuevoProducto);
    public void ModificarNombreProducto(int idProducto, string nombre);
    public void ModificarProducto(Productos producto);
    public List<Productos> GetProductosRegistrados();
    public Productos DetalleProducto(int idProducto);
    public bool DeleteProductoById(int idProducto);
    public bool DeleteDetalleByIdProducto(int idProducto);
    public bool DeleteProducto(int idProducto);
}