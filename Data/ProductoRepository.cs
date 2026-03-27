using DSWI_cibertec_demo.Models;
using Microsoft.Data.SqlClient;

namespace DSWI_cibertec_demo.Data
{
    public class ProductoRepository
    {
        private readonly string _connectionString;

        public ProductoRepository(IConfiguration connfiguration)
        {
            _connectionString = connfiguration.GetConnectionString("CibertecConnection");

        }

        public async Task AgregarProductoAsync(ProductoModel producto)
        {
            var sql = "insert into Producto2(Nombre , Precio ,Cantidad , Estado) values (@Nombre , @Precio , @Cantidad , @Estado)";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Nombre", producto.Nombre);
                cmd.Parameters.AddWithValue("@Precio", producto.Precio);
                cmd.Parameters.AddWithValue("@Cantidad", producto.Cantidad);
                cmd.Parameters.AddWithValue("@Estado", producto.Estado);
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

            }
        }
    }

}
