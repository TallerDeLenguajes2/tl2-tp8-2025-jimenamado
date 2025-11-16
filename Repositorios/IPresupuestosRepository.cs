using TP8.Models;
public interface IPresupuestosRepository
{
    public void CrearPresupuesto(Presupuestos nuevoPresupuesto);
    public void AgregarProdyCantAPresupuesto(int idPresupuesto, int idProducto, int cantidad);
    public List<Presupuestos> GetPresupuestosRegistrados();
    public Presupuestos DetallePresupuesto(int idPresupuesto);
    public Presupuestos GetPresupuestoById(int id);
    public void ModificarPresupuesto(Presupuestos presupuesto);
    public bool DeletePresupuestoById(int idPresupuesto);
    public bool DeleteDetallePresupuestoById(int idPresupuesto);
    public void DeletePresupuesto(int idPresupuesto);
}