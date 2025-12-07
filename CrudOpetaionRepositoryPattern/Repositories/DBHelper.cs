using CrudOpetaionRepositoryPattern.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace CrudOpetaionRepositoryPattern.Repositories
{

    public interface IDBHelper
    {

        Task<DataTable> ExecuteDataTableAsync(string procedureName, SqlParameter[] parameters = null);
        Task<int> ExecuteNonQueryAsync(string procedureName, SqlParameter[] parameters = null);
        Task<object> ExecuteScalarAsync(string procedureName, SqlParameter[] parameters = null);
    }


    public class DBHelper : IDBHelper
    {
        private readonly string? _constring;
        public DBHelper(IConfiguration configuration) {
            _constring = configuration.GetConnectionString("DefaultConnection");

        }

        private SqlConnection GetConnection() => new SqlConnection(_constring);


        public async Task<DataTable> ExecuteDataTableAsync(string procedureName, SqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(procedureName, con))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                await con.OpenAsync();
                await Task.Run(() => adapter.Fill(dt)); // DataAdapter has no async Fill
            }

            return dt;
        }

        public async Task<int> ExecuteNonQueryAsync(string procedureName, SqlParameter[] parameters = null)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(procedureName, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                await con.OpenAsync();
                return await cmd.ExecuteNonQueryAsync();
            }
        }

        public  async Task<object> ExecuteScalarAsync(string procedureName, SqlParameter[] parameters = null)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(procedureName, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                await con.OpenAsync();
                return await cmd.ExecuteScalarAsync();
            }
        }
    }
}
