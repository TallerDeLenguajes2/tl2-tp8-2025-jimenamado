using TP8.Models;
using System.ComponentModel;
using Microsoft.Data.Sqlite;
using SQLitePCL;
using Microsoft.VisualBasic;
using System.Globalization;


public class PresupuestosRepository : IPresupuestosRepository
{
    string cadenaDeConexion = "Data Source=db/Tienda.db";

    public void CrearPresupuesto(Presupuestos nuevoPresupuesto)
    {
        string sql = $"INSERT INTO Presupuestos(NombreDestinatario, FechaCreacion) VALUES (@NombreDestinatario, @FechaCreacion)";

        using (SqliteConnection connection = new SqliteConnection(cadenaDeConexion))
        {
            connection.Open();
            var command = new SqliteCommand(sql, connection);
            command.Parameters.Add(new SqliteParameter("@NombreDestinatario", nuevoPresupuesto.NombreDestinatario));
            command.Parameters.Add(new SqliteParameter("@FechaCreacion", nuevoPresupuesto.FechaCreacion));

            command.ExecuteNonQuery();

            connection.Close();


        }

    }
    public void AgregarProdyCantAPresupuesto(int idPresupuesto, int idProducto, int cantidad)
    {
        string sql = $"INSERT INTO PresupuestosDetalle (idPresupuesto, idProducto, Cantidad) VALUES (@idPresupuesto, @idProducto, @Cantidad)";

        using (SqliteConnection connection = new SqliteConnection(cadenaDeConexion))
        {
            connection.Open();

            var command = new SqliteCommand(sql, connection);
            command.Parameters.Add(new SqliteParameter("@idPresupuesto", idPresupuesto));
            command.Parameters.Add(new SqliteParameter("@idProducto", idProducto));
            command.Parameters.Add(new SqliteParameter("@Cantidad", cantidad));

            command.ExecuteNonQuery();

            connection.Close();

        }

    }

    public List<Presupuestos> GetPresupuestosRegistrados()
    {
        List<Presupuestos> ListadoPresupuestos = new List<Presupuestos>();

        string sql = $"SELECT * FROM Presupuestos";

        using (SqliteConnection conexion = new SqliteConnection(cadenaDeConexion))
        {
            conexion.Open();
            var command = new SqliteCommand(sql, conexion);

            using (SqliteDataReader reader = command.ExecuteReader())
            {

                while (reader.Read()) //lee linea por linea
                {
                    Presupuestos presupuesto = new Presupuestos(); // un presupuesto para agregar a la lista

                    presupuesto.IdPresupuesto = Convert.ToInt32(reader["idPresupuesto"]);
                    presupuesto.NombreDestinatario = reader["NombreDestinatario"].ToString();
                    presupuesto.FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"]);

                    ListadoPresupuestos.Add(presupuesto);
                }

            }
            conexion.Close();
        }

        return ListadoPresupuestos;
    }

    public Presupuestos DetallePresupuesto(int idPresupuesto)
    {
        string sql = @"
                    SELECT 
                        p.idPresupuesto,
                        p.NombreDestinatario,
                        p.FechaCreacion,
                        pr.idProducto,
                        pr.Descripcion,
                        d.Cantidad,
                        pr.Precio AS Precio_unitario
                    FROM Presupuestos p 
                    INNER JOIN PresupuestosDetalle d ON p.idPresupuesto = d.idPresupuesto 
                    INNER JOIN Productos pr ON d.idProducto = pr.idProducto
                    WHERE p.idPresupuesto = @idPresupuesto";

        
        Presupuestos presupuesto = null;

        using (SqliteConnection connection = new SqliteConnection(cadenaDeConexion))
        {
            connection.Open();
            var command = new SqliteCommand(sql, connection);
            command.Parameters.Add(new SqliteParameter("@idPresupuesto", idPresupuesto));

            using (SqliteDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    if (presupuesto == null)
                    {
                        presupuesto = new Presupuestos();
                        presupuesto.IdPresupuesto = Convert.ToInt32(reader["idPresupuesto"]);
                        presupuesto.NombreDestinatario = reader["NombreDestinatario"].ToString();
                        //presupuesto.FechaCreacion = DateTime.ParseExact(reader["FechaCreacion"].ToString(), "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                        presupuesto.FechaCreacion = DateTime.Parse(reader["FechaCreacion"].ToString());
                        presupuesto.Detalle = new List<PresupuestosDetalle>();
                    }

                    var producto = new Productos();
                    producto.IdProducto = Convert.ToInt32(reader["idProducto"]);
                    producto.Descripcion = reader["Descripcion"].ToString();
                    producto.Precio = Convert.ToInt32(reader["Precio_unitario"]);

                    var detalle = new PresupuestosDetalle();

                    detalle.Producto = producto;
                    detalle.Cantidad = Convert.ToInt32(reader["Cantidad"]);

                    presupuesto.Detalle.Add(detalle);

                }
            }
            connection.Close();
        }
        return presupuesto;

    }
    public Presupuestos GetPresupuestoById(int id)
    {
        string sql = $"SELECT * FROM Presupuestos WHERE idPresupuesto = @idPresupuesto";

        Presupuestos presupuesto = new Presupuestos();

        using(SqliteConnection connection = new SqliteConnection(cadenaDeConexion))
        {
            connection.Open();
            
            var command = new SqliteCommand(sql,connection);
            command.Parameters.Add(new SqliteParameter("@idPresupuesto",id));

            using (SqliteDataReader reader = command.ExecuteReader())
            {
                if (reader.Read())
                {
                    presupuesto.IdPresupuesto = Convert.ToInt32(reader["idPresupuesto"]);
                    presupuesto.NombreDestinatario = reader["NombreDestinatario"].ToString();
                    presupuesto.FechaCreacion = DateTime.Parse(reader["FechaCreacion"].ToString());
                }
            }

            connection.Close();
        }
        return presupuesto;;
    }

    public void ModificarPresupuesto(Presupuestos presupuesto)
    {
        string sql= $"UPDATE Presupuestos SET idPresupuesto = @idPresupuesto, NombreDestinatario = @NombreDestinatario, FechaCreacion =@FechaCreacion WHERE idPresupuesto = @idPresupuesto";

        using(SqliteConnection connection = new SqliteConnection(cadenaDeConexion))
        {
            connection.Open();

            var command = new SqliteCommand(sql,connection);
            command.Parameters.Add(new SqliteParameter("@idPresupuesto", presupuesto.IdPresupuesto));
            command.Parameters.Add(new SqliteParameter("@NombreDestinatario",presupuesto.NombreDestinatario));
            command.Parameters.Add(new SqliteParameter("@FechaCreacion", presupuesto.FechaCreacion));

            command.ExecuteNonQuery();
            connection.Close();
        }
    }



    public bool DeleteDetallePresupuestoById(int idPresupuesto)
    {
        {
            string sql = $"DELETE FROM PresupuestosDetalle WHERE idPresupuesto = @idPresupuesto";
            bool presupuestoEliminado = false;

            using (SqliteConnection connection = new SqliteConnection(cadenaDeConexion))
            {
                connection.Open();
                var command = new SqliteCommand(sql, connection);
                command.Parameters.Add(new SqliteParameter("@idPresupuesto", idPresupuesto));

                if (command.ExecuteNonQuery() > 0)
                {
                    presupuestoEliminado = true;
                }
                connection.Close();
            }
            return presupuestoEliminado;
        }

    }
    public bool DeletePresupuestoById(int idPresupuesto)
    {
        string sql = $"DELETE FROM Presupuestos WHERE idPresupuesto = @idPresupuesto";
        bool presupuestoEliminado = false;

        using (SqliteConnection connection = new SqliteConnection(cadenaDeConexion))
        {
            connection.Open();
            var command = new SqliteCommand(sql, connection);
            command.Parameters.Add(new SqliteParameter("@idPresupuesto", idPresupuesto));

            if (command.ExecuteNonQuery() > 0)
            {
                presupuestoEliminado = true;
            }
            connection.Close();
        }
        return presupuestoEliminado;
    }

    public void DeletePresupuesto(int idPresupuesto)
    {
        DeleteDetallePresupuestoById(idPresupuesto);
        DeletePresupuestoById(idPresupuesto);
    }
}






