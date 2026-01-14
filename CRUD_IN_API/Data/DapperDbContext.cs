using Microsoft.Data.SqlClient;
using System.Data;

namespace CRUD_IN_API.Data
{
    public class DapperDbContext
    {
        private readonly IConfiguration _configuration;
        private readonly string cs ="";
        public DapperDbContext(IConfiguration configuration)
        {
            _configuration = configuration;
            cs = _configuration.GetConnectionString("dbconn")?.ToString() ?? "";
        }

        //Create an Connection With DataBase when this method called
        public IDbConnection GetConnection()
        {
            return new SqlConnection(cs);
        }

    }
}
