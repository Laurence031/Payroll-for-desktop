using payrollfinals.Models;

namespace payrollfinals.Data
{
    // Mga paraan ng pag-access sa data ng empleyado
    public interface IEmployeeRepository
    {
        List<Employee> GetAll();
        Employee? GetById(string id);
        void Add(Employee emp, string password);
        void Update(Employee emp, string? password = null);
        void Delete(string id);
        bool UsernameExists(string username, string? exceptEmployeeId = null);
    }
}