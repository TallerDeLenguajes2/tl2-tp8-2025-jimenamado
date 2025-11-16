using System.ComponentModel;
using Microsoft.Data.Sqlite;
using SQLitePCL;
using TP8.Models;

public class ProductoRepository : IProductoRepository
{
    string cadenaDeConexion = "Data Source=db/Tienda.db";

    public void CrearProducto(Productos nuevoProducto)
    {
        string sql = $"INSERT INTO Productos (Descripcion,Precio) VALUES (@Descripcion, @Precio)";

        using (SqliteConnection connection = new SqliteConnection(cadenaDeConexion))
        {
            connection.Open();

            var command = new SqliteCommand(sql, connection);
            command.Parameters.Add(new SqliteParameter("@Descripcion", nuevoProducto.Descripcion));
            command.Parameters.Add(new SqliteParameter("@Precio", nuevoProducto.Precio));

            command.ExecuteNonQuery();

            connection.Close();
        }
    }

    public void ModificarNombreProducto(int idProducto, string nombre)
    {
        string sql = $"UPDATE Productos SET Descripcion = @Descripcion WHERE idProducto = @idProducto";

        using (SqliteConnection connection = new SqliteConnection(cadenaDeConexion)) 
        {
            connection.Open();

            var command = new SqliteCommand(sql, connection);
            command.Parameters.Add(new SqliteParameter("@idProducto", idProducto));
            command.Parameters.Add(new SqliteParameter("@Descripcion", nombre));

            command.ExecuteNonQuery();

            connection.Close();
        }
    }
    public void ModificarProducto(Productos producto)
    {
        string sql = $"UPDATE Productos SET idProducto = @idProducto, Descripcion = @Descripcion, Precio = @Precio WHERE idProducto = @idProducto";

        using (SqliteConnection connection = new SqliteConnection(cadenaDeConexion))
        {
            connection.Open();
            var command = new SqliteCommand(sql,connection);
            command.Parameters.Add(new SqliteParameter("@idProducto", producto.IdProducto));
            command.Parameters.Add(new SqliteParameter("@Descripcion",producto.Descripcion));
            command.Parameters.Add(new SqliteParameter("@Precio", producto.Precio));

            command.ExecuteNonQuery();

            connection.Close();
        }
    }

    public List<Productos> GetProductosRegistrados()
    {
        List<Productos> GetProductosRegistrados = new List<Productos>();

        string sql = $"SELECT * FROM Productos";

        using (SqliteConnection connection = new SqliteConnection(cadenaDeConexion))
        {
            connection.Open();

            var command = new SqliteCommand(sql, connection);

            using (SqliteDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    int idProducto = Convert.ToInt32(reader["IdProducto"]);
                    string descripcion = reader["Descripcion"].ToString();
                    int precio = Convert.ToInt32(reader["Precio"]);

                    Productos producto = new Productos(idProducto, descripcion, precio);
                    GetProductosRegistrados.Add(producto);
                }
            }
            connection.Close();

        }
        return GetProductosRegistrados;
    }


    public Productos DetalleProducto(int idProducto)
    {

        string sql = $"SELECT * FROM Productos WHERE idProducto = @idProducto";

        Productos producto = new Productos();

        using (SqliteConnection connection = new SqliteConnection(cadenaDeConexion))
        {
            connection.Open();
            var command = new SqliteCommand(sql, connection);
            command.Parameters.Add(new SqliteParameter("@idProducto", idProducto));

            using (SqliteDataReader reader = command.ExecuteReader())
            {
                if (reader.Read())
                {
                    producto.IdProducto = Convert.ToInt32(reader["idProducto"]);
                    producto.Descripcion = reader["Descripcion"].ToString();
                    producto.Precio = Convert.ToInt32(reader["Precio"]);
                }
            }
            connection.Close();

            return producto;

        }
    }

    public bool DeleteProductoById(int idProducto)
    {
        string sql = $"DELETE FROM Productos WHERE idProducto = @idProducto";
        bool productoEliminado = false;

        using (SqliteConnection connection = new SqliteConnection(cadenaDeConexion))
        {
            connection.Open();

            var command = new SqliteCommand(sql, connection);
            command.Parameters.Add(new SqliteParameter("@idProducto", idProducto));

            if (command.ExecuteNonQuery() > 0)
            {
                productoEliminado = true;
            }
            connection.Close();

        }
        return productoEliminado;

    }
    public bool DeleteDetalleByIdProducto(int idProducto)
    {
        string sql = $"DELETE FROM PresupuestosDetalle WHERE idProducto = @idProducto";
        bool productoEliminado = false;

        using (SqliteConnection connection = new SqliteConnection(cadenaDeConexion))
        {
            connection.Open();

            var command = new SqliteCommand(sql, connection);
            command.Parameters.Add(new SqliteParameter("@idProducto", idProducto));

            if (command.ExecuteNonQuery() > 0)
            {
                productoEliminado = true;
            }
            connection.Close();

        }
        return productoEliminado;

    }
    
    public bool DeleteProducto(int idProducto)
    {
        DeleteDetalleByIdProducto(idProducto);
        DeleteProductoById(idProducto);

        if ( DeleteDetalleByIdProducto(idProducto) && DeleteProductoById(idProducto))
        {
            return true;
        }else
        {
            return false;
        }
    }


}