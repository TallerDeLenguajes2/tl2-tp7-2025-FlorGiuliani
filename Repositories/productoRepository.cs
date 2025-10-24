using Microsoft.Data.Sqlite;

public class ProductoRepository
{
    private string connectionString = "Data Source = Tienda.db";
    public void Alta(Producto producto)
    {
        //private string _conecctionString = "Data Source = DB/Tienda.db"
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        string sql = "INSERT INTO Producto (Descripcion, Precio) VALUES (@Descripcion, @Precio)";

        using var comando = new SqliteCommand(sql, connection);

        comando.Parameters.Add(new SqliteParameter("@Descripcion", producto.Descripcion));
        comando.Parameters.Add(new SqliteParameter("@Precio", producto.Precio));

        comando.ExecuteNonQuery();
    }

    /*public int Alta(Producto producto)
    {
        int nuevoId = 0;
        // LAST.INSERT.
    }*/


    public List<Producto> GetAll()
    {
        List<Producto> listProductos = new List<Producto>(); 

        using (var connection = new SqliteConnection(connectionString))
        connection.Open();

        var command = new SqliteCommand(QueryString,connectionString));
        using (var reader = command.executeReader())
        {
            IdProducto = reader.getInt32(reader.GetOrdinal("IdProducto"));
        }

        return listProductos;
    }
}

