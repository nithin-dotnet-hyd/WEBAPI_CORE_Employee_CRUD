using WEBAPI_CORE_Employee_CRUD.Models;

namespace WEBAPI_CORE_Employee_CRUD.Repositories
{
    public interface IEmployeeRepository
    {
        Employee GetEmployeeById(int id);
        IEnumerable<Employee> GetAllEmployees();
        IEnumerable<Employee> GetEmployeesByDept(string dept);
        void AddEmployee(Employee employee);
        void DeleteEmployee(int id);
        void UpdateEmployee(int id,Employee employee);
        void UpdateEmployeeEmail(int id,string email);
       
    }
}
