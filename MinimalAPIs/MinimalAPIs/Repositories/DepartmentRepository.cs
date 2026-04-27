using Dapper;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Identity.Client;
namespace MinimalAPIs.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly string _connectionstring;

        public DepartmentRepository(IConfiguration configuration)
        {
            _connectionstring = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connecton string 'DefaultConnection' was not found." );
        }

        private IDbConnection CreateConnection() => new SqlConnection(_connectionstring);

        public async Task<IEnumerable<Department>> GetAllAsync()
        {
            using var conn = CreateConnection();
            var sql = "SELECT * FROM Departments";
            return await conn.QueryAsync<Department>(sql);
        }

        public async Task<Department?> GetByIdAsync(int id)
        {
            using var conn = CreateConnection();
            var sql = "SELECT Id, Name, Location FROM Departments WHERE Id = @id";
            return await conn.QueryFirstOrDefaultAsync<Department>(sql, new { Id = id });
        }

        public async Task<Department> InsertAsync(Department department)
        {
            using var conn = CreateConnection();
            var sql = @"INSERT INTO Departments (Name, Location) VALUES (@Name, @Location);
                 SELECT CAST(SCOPE_IDENTITY() as int);";
            var newId = await conn.ExecuteScalarAsync<int>(sql, new { department.Name, department.Location });
            department.Id = newId;
            return department;
        }

        public async Task<bool> UpdateAsync(int id, Department department)
        {
            using var conn = CreateConnection();
            var sql = @"UPDATE Departments SET Name = @Name, Location = @Location  WHERE Id = @id";
            var affectedRows = await conn.ExecuteAsync(sql, new { department.Name, department.Location, Id = id });
            return affectedRows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = CreateConnection();
            var sql = "DELETE FROM Departments WHERE Id = @Id";
            var affectedRows = await conn.ExecuteAsync(sql, new { Id = id });
            return affectedRows > 0;
        }
    }
}
